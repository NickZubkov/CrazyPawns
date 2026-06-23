using System;

namespace CrazyPawn
{
    public interface IInputService
    {
        public IObservable<PointerInfo> PointerDown { get; }
        public IObservable<PointerInfo> PointerUp { get; }
        public IObservable<PointerInfo> PointerDrag { get; }
        public IObservable<PointerInfo> RightPointerDown { get; }
        public IObservable<float> Scroll { get; }
        public PointerInfo Sample();
    }
}
