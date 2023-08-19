using System;
using System.Collections;

using UnityEngine;

namespace AudioGrid
{
    /// <summary>
    /// The AudioGridController is the 'Controller' part of MVC and is responsible for handling input, and calling
    /// suitable methods on the Model in response. The Controller can see the Model (only), but it has no knowledge of
    /// any View(s).
    /// </summary>
    [Serializable]
    public class AudioGridController : MonoBehaviour
    {
        /// <summary>
        /// Reference to the AudioGridModel that this controller manipulates.
        /// </summary>
        [SerializeField] private AudioGridModel _audioGridModel;

        
        
        /// <summary>
        /// State of
        /// </summary>


        private bool VERBOSE = true;

        // Start is called before the first frame update
        void Start()
        {
            if (!_audioGridModel) { Debug.LogWarning("AudioGridModel is not attached - please attach one!"); }
        }

        // Update is called once per frame
        //void Update() { }

        /// <summary>
        /// OnClick handler for the AudioGridView's play/stop button - starts or stops playback accordingly.
        /// </summary>
        public void OnClickTogglePlayStopButton()
        {
            _audioGridModel.TogglePlayMode();
            var currentPlaybackMode = _audioGridModel.PlaybackMode;
            if (VERBOSE) { Debug.Log("[VERBOSE] Toggled playback mode to: " + currentPlaybackMode); }

            
            if (currentPlaybackMode == PlaybackMode.Stopped)
            {
                StopCoroutine(nameof(PerformPlayheadScrubbing));
            }
            else
            {
                StartCoroutine(nameof(PerformPlayheadScrubbing));
            }
        }

        /// <summary>
        /// Event handler for when the user adjusts the volume slider.
        /// </summary>
        /// <param name="value">The value provided by the slider.</param>
        public void OnVolumeSliderChanged(float value)
        {
            if (VERBOSE) { Debug.Log("[VERBOSE] Volume slider value now: " + value); }
        }
        
        /// <summary>
        /// Coroutine to play all the samples at the given playhead position, then wait a while then move the playhead
        /// and do the same again.
        /// </summary>
        /// <returns></returns>
        IEnumerator PerformPlayheadScrubbing()
        {
            if (VERBOSE) { Debug.Log("[VERBOSE] Starting playhead scrubbing."); }
            
            _audioGridModel.ResetPlayheadPosition();

            // Loop indefinitely - we terminate this coroutine when the playmode gets toggles from Playing to Stopped
            while (true)
            {
                _audioGridModel.PlaySamples();
                yield return new WaitForSeconds(_audioGridModel.GetBeatIntervalSecs());
                _audioGridModel.StepPlayhead();
            }
        }
        
    }
}