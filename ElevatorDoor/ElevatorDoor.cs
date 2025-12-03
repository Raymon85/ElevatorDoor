namespace ElevatorDoor
{
    public enum DoorState
    {
        Closed,
        Opening,
        Open,
        Closing
    }

    public class ElevatorDoor
    {
        public DoorState State { get; private set; }

        public bool SensorDetected { get; private set; }

        public ElevatorDoor()
        {
            State = DoorState.Closed;
            SensorDetected = false;
        }

        public void Open()
        {
            if (State == DoorState.Closed)
            {
                State = DoorState.Opening;
            }
        }

        public void Close()
        {
            if (State == DoorState.Open && !SensorDetected)
            {
                State = DoorState.Closing;
            }
        }

        public void CompleteOpen()
        {
            if (State == DoorState.Opening)
            {
                State = DoorState.Open;
            }
        }

        public void CompleteClose()
        {
            if (State == DoorState.Closing)
            {
                State = DoorState.Closed;
            }
        }

        public void TriggerSensor()
        {
            SensorDetected = true;

            if (State == DoorState.Closing)
            {
                State = DoorState.Opening;
            }
        }

        public void ClearSensor()
        {
            SensorDetected = false;
        }
    }
}
