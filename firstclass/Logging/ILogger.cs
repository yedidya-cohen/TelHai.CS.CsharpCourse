namespace Telhai.CS.sharpCourse.Services.logging
{
    public interface ILogger
    {
        static abstract Logger Instatnce { get; }

        static abstract Logger GetInstance(string path = "");
        static abstract void Log(string msg);
        static abstract void Log(string msg, LogLevel level);
    }
}