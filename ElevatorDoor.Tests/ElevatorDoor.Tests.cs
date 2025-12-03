using Xunit;
using ElevatorDoor;

namespace ElevatorDoor.Tests
{
    public class ElevatorDoorTests
    {
        // TEST 1: Ny dörr ska vara stängd
        [Fact]
        public void Newdoor_ShouldstartClosed()
        {
            // Arrange
            var door = new ElevatorDoor();

            // Assert
            Assert.Equal(DoorState.Closed, door.State);
            Assert.False(door.SensorDetected);
        }

        // TEST 2: Dörren ska kunna öppnas från stängt läge
        [Fact]
        public void Open_WhenClosed_ShouldChangeStateToOpening()
        {
            // Arrange
            var door = new ElevatorDoor();

            // Act
            door.Open();

            // Assert
            Assert.Equal(DoorState.Opening, door.State);
        }

        // TEST 3: Dörren ska kunna slutföra öppningen
        [Fact]
        public void CompleteOpen_WhenOpening_ShouldChangeStateToOpen()
        {
            // Arrange
            var door = new ElevatorDoor();
            door.Open();
            door.CompleteOpen();

            // Assert
            Assert.Equal(DoorState.Open, door.State);
        }

        // TEST 4: Dörren ska kunna stängas när den är öppen
        [Fact]
        public void Close_WhenOpen_ShouldChangeStateToClosing()
        {
            // Arrange
            var door = new ElevatorDoor();
            door.Open();
            door.CompleteOpen();

            // Act
            door.Close();

            // Assert
            Assert.Equal(DoorState.Closing, door.State);
        }

        // TEST 5: Dörren ska kunna slutföra stängningen
        [Fact]
        public void CompleteClose_WhenClosing_ShouldChangeStateToClosed()
        {
            // Arrange
            var door = new ElevatorDoor();
            door.Open();
            door.CompleteOpen();
            door.Close();

            // Act
            door.CompleteClose();

            // Assert
            Assert.Equal(DoorState.Closed, door.State);
        }

        // TEST 6: Sensorn ska stoppa stängningen
        [Fact]
        public void Close_WhenSensorDetected_ShouldNotClose()
        {
            // Arrange
            var door = new ElevatorDoor();
            door.Open();
            door.CompleteOpen();
            door.TriggerSensor(); // Någon står i vägen

            // Act
            door.Close();

            // Assert
            Assert.Equal(DoorState.Open, door.State); // Dörren ska stanna öppen
        }

        // TEST 7: Sensorn ska öppna dörren om den håller på att stängas
        [Fact]
        public void TriggerSensor_WhenClosing_ShouldReopenDoor()
        {
            // Arrange
            var door = new ElevatorDoor();
            door.Open();
            door.CompleteOpen();
            door.Close(); // Dörren börjar stängas

            // Act
            door.TriggerSensor(); // Någon kommer in i vägen

            // Assert
            Assert.Equal(DoorState.Opening, door.State);
            Assert.True(door.SensorDetected);
        }

        // TEST 8: Dörren ska inte stängas helt när sensorn är aktiv
        [Fact]
        public void CompleteClose_WhenSensorActive_ShouldNotClose()
        {
            // Arrange
            var door = new ElevatorDoor();
            door.Open();
            door.CompleteOpen();
            door.Close();
            door.TriggerSensor();

            // Act
            door.CompleteClose();

            // Assert
            Assert.NotEqual(DoorState.Closed, door.State);
        }

        // TEST 9: Dörren ska kunna stängas efter att sensorn rensats
        [Fact]
        public void Close_AfterSensorCleared_ShouldClose()
        {
            // Arrange
            var door = new ElevatorDoor();
            door.Open();
            door.CompleteOpen();
            door.TriggerSensor();
            door.CompleteOpen(); // Öppna helt igen
            door.ClearSensor(); // Sensorn är klar

            // Act
            door.Close();
            door.CompleteClose();

            // Assert
            Assert.Equal(DoorState.Closed, door.State);
        }
    }
}

