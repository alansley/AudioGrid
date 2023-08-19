using System;

using UnityEngine;

namespace MVC
{
    /// <summary>
    /// The Model in MVC represents the data storage. It does not perform any complex manipulation of the data (that's
    /// the Controller's job), and it does not provide any visual representation (that's the View's job).
    ///
    /// Note: The MVC Clock Model *IS* a MonoBehaviour so we can easily link it to views in the Unity inspector, but we
    /// don't provide it with any lifetime methods (Start, Update, etc.).
    /// </summary>
    public class MvcClockModel : MonoBehaviour
    {
        /// <summary>
        /// Our current DateTime.
        /// </summary>
        private DateTime _currentDateTime;

        /// <summary>
        /// Action which takes a DateTime object that we can invoke to inform all subscribed views about the new data.
        /// </summary>
        public event Action<DateTime> ClockWasUpdated;

        /// <summary>
        /// Method to update the current DateTime to a specified value (called from the `MvcClockController`).
        /// </summary>
        /// <param name="dt">The DateTime to set as the current DateTime.</param>
        public void UpdateClockData(DateTime dt)
        {
            _currentDateTime = dt;

            // Inform the View(s) that the clock has updated
            ClockWasUpdated?.Invoke(_currentDateTime);
        }
    }
}