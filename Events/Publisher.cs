class Publisher
{
    public delegate void MyeventHandler();  // declared the delegate
    public event MyeventHandler SomeEvent;  // declared the variable

    public void onSomeEvent()
    {
        if(SomeEvent != null)
        {
            SomeEvent();
        }
    }
}