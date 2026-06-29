using System;
using _Project.Code.ApplicationLogic.Interfaces;
using UnityEngine;

namespace _Project.Code.Infrastructure.Logging
{
    public class UnityApplicationLogger : IApplicationLogger
    {
        public void LogException(Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
