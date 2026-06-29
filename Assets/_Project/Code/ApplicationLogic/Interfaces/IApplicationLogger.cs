using System;

namespace _Project.Code.ApplicationLogic.Interfaces
{
    // Boundary adapter for logging without referencing UnityEngine from application logic.
    public interface IApplicationLogger
    {
        void LogException(Exception exception);
    }
}
