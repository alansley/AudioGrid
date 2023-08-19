using System;
using UnityEngine;

namespace MVC
{
    /// <summary>
    /// Abstract MonoBehaviour class to represent a View class for a clock.
    ///
    /// Concrete implementations of this class (such as `MvcDigitalClock`, `MvcAnalogueClock` etc.) must implement the
    /// `UpdateClockDetails` method.
    /// </summary>
    public abstract class MvcClockView : MonoBehaviour
    {
        protected abstract void UpdateClockDetails(DateTime dt);
    }
}