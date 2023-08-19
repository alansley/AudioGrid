using System;
using System.Collections;
using UnityEngine;

namespace MVC
{
    /// <summary>
    /// The Controller class provides the logic and input that drives the Model, which in turn updates the Views which
    /// subscribe to the Model.
    /// </summary>
    public class MvcClockController : MonoBehaviour
    {
        /// <summary>
        /// Reference to our instance of MvcClockModel.
        /// </summary>
        [SerializeField] private MvcClockModel _mvcClockModel;

        /// <summary>
        /// Some details for the clock controller to control.
        /// </summary>
        [SerializeField] private float _clockUpdatesPerSecond = 10;

        /// <summary>
        /// How many seconds between each update of the clock.
        /// </summary>
        private float _clockUpdateDelaySecs;
        
        /// <summary>
        /// Unity Start hook.
        /// </summary>
        void Start()
        {
            if (!_mvcClockModel)
            {
                Debug.LogWarning("MvcClockModel is not set on the MvcClockController!");
                return;
            }
            StartCoroutine(nameof(UpdateClock));
        }

        /// <summary>
        /// Coroutine to update the clock at a given number of updates per second.
        /// </summary>
        IEnumerator UpdateClock()
        {
            _clockUpdateDelaySecs = 1f / _clockUpdatesPerSecond;
            while (true)
            {
                yield return new WaitForSeconds(_clockUpdateDelaySecs);

                // Note: In MVC this update of the Model causes the model to emit an event picked up by the View(s)!
                _mvcClockModel.UpdateClockData(DateTime.UtcNow);
            }
        }
    }
}