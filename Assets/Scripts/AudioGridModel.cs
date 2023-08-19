using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using NaughtyAttributes;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace AudioGrid
{

    /// <summary>
    /// Class to describe a specific AudioGridModel instance.
    /// </summary>
    
    public class AudioGridModel : MonoBehaviour
    {
        /// <summary>
        /// The suite of sample data and playback settings we wish to use with this AudioGridModel.
        /// </summary>
        [SerializeField] private AudioGridModelData _audioGridModelData;

        public SampleMode SampleMode => _audioGridModelData.SampleMode;

        public void OnPlaybackPointValueChanged(bool value)
        {
            
        }
        
        //[HorizontalLine]
        //[Header("AudioGridModelData Preview")]
        
        /*
        // TODO: Should this be for everything, or should it be per-channel?
        [NaughtyAttributes.ReadOnly]
        [AllowNesting]
        public EmptyPlaybackPointPolicy _emptyPlaybackPointPolicy = EmptyPlaybackPointPolicy.KeepPlaying;

        /// <summary>
        /// The mode that this AudioGrid operates in - either we slice a sample and spread the slices across channels,
        /// or we allow the user to provide samples for each channel individually.
        /// </summary>
        public SampleMode _sampleMode => _audioGridModelData.SampleMode;

        [NaughtyAttributes.ReadOnly]
        [AllowNesting]
        //public SampleMode SampleMode = _audioGridModelData.SampleMode;
        
        [ShowIf(nameof(_sampleMode), SampleMode.IndividualSamples)]
        [SerializeField] private int BPM = 100;
        
        /// <summary>
        /// The playback volume of this AudioGrid in the range 0f..1f inclusive.
        /// </summary>
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        /// <summary>
        /// How many bars of music should be displayed? This affects how many playback-points we have based on the time
        /// signature (below). For example, 2 bars in a FourFour time signature would result in 8 playback points,
        /// unless `_useHalfNotes` is true in which case it would be 16.
        /// </summary>
        // TODO: This is COLUMNS!
        [SerializeField, Range(1, 4)] private int _barCount = 2;

        /// <summary>
        /// Whether we should include half-notes in our playback points. For example, a single bar in FourFour time
        /// would have 4 playback points with half-notes off (1-2-3-4) and 8 playback points with half-notes on
        /// (1-&-2-&-3-&-4-&).
        /// </summary>
        [SerializeField] private bool _useHalfNotes = false;
        
        /// <summary>
        /// The time signature we should use. This affects how many playback-points we have in combination with the
        /// number of bars (above) worth of playback points we should display. For example, 2 bars in a ThreeFour time
        /// signature would result in 6 playback points.
        /// </summary>
        [SerializeField] private TimeSignature _timeSignature = TimeSignature.FourFour;



        /// <summary>
        /// How many channels are there? This equates to how many samples we have and is represented by rows in the grid.
        /// This number does NOT include the "Control" channel which is used by the playhead to move left/right and
        /// reverse direction when it hits any blockers.
        /// </summary>
        // TODO: This is ROWS!
        //[ShowIf("_audioGridMode", AudioGridMode.SlicedSample)]
        //[SerializeField] private int _numSamples;

        /// <summary>
        /// Property to allow the user to provide a sample for us to slice up - only visible if we are using the
        /// `SlicedSample` AudioGridMode.
        /// </summary>
        [ShowIf(nameof(_sampleMode), SampleMode.SlicedSample)]
        [SerializeField] private AudioClip _slicedSample;
        
        /// <summary>
        /// Property to allow the user to provide a suite of custom samples, where each sample is assigned to its own
        /// channel - onl visible if we are using the `IndividualSamples` AudioGridMode.
        /// </summary>
        [ShowIf(nameof(_sampleMode), SampleMode.IndividualSamples)]
        [SerializeField] private List<AudioClip> _individualSamples = new List<AudioClip>();
        */

        /// <summary>
        /// Synthesised list of slices samples used when the SampleMode is `SlicedSample`.
        /// We synthesize this data by taking the AudioGridModelData's sliced sample and slicing it up into however many
        /// sections we should.
        /// </summary>
        private List<AudioClip> _slicedSamples;
        
        /// <summary>
        /// How many individual samples are there? If the SampleMode is `IndividualSamples` we look at the count of
        /// individual samples stored in the AudioGridModelData, otherwise we look at the count of our synthesised
        /// list of sliced sampels. 
        /// </summary>
        public int NumIndividualSamples
        {
            get
            {
                if (SampleMode == SampleMode.IndividualSamples)
                {
                    return _audioGridModelData.IndividualSamples.Count;
                }
                // Implied else that it must be `SampleMode.SlicedSample`
                return _slicedSamples.Count;
            }
        }

        /// <summary>
        /// How many points are there at which we can play a sample? This equates to the columns in the grid. When the
        /// playhead (moving horizontally) reaches a playback point it either plays a sample if there's something there,
        /// or it doesn't if there's not.
        /// </summary>
        public int NumPlaybackPoints => GetNumPlaybackPoints();
        
        

        /// <summary>
        /// The position of the playhead (i.e., which column it is in).
        /// </summary>
        private int _playheadPosition = 1;
        
        /// <summary>
        /// Whether this AudioGrid is currently playing or is stopped.
        /// </summary>
        private PlaybackMode _playbackMode = PlaybackMode.Stopped;
        public PlaybackMode PlaybackMode => _playbackMode;

        private PlayheadDirection _playheadDirection = PlayheadDirection.Forwards;

        private bool VERBOSE = true;
        
        //public float NoteIntervalSecs => GetNoteIntervalSecs();
        
        // IMPORTANT: As a ScriptableObject, we do not have access to life-cycle methods like Start/Update etc. and
        // must instead manually instigate method calls through the AudioGridController associated with this
        // AudioGridModel instance.


        /// <summary>
        /// Method to update how many playback points we have based on the number of bars we're displaying and our
        /// time signature. Returns the calculated value so we can use this method as an assigner.
        /// </summary>
        /*
        public int UpdateNumPlaybackPoints()
        {
            _numPlaybackPoints = _barCount * GetNumPlaybackPoints(_timeSignature);
            return _numPlaybackPoints;
        }
        */

        /// <summary>
        /// Method to toggle the playmode between Playing and Stopped.
        /// </summary>
        public void TogglePlayMode()
        {
            _playbackMode = _playbackMode == PlaybackMode.Playing
                ? PlaybackMode.Stopped
                : PlaybackMode.Playing;
        }

        public float GetBeatIntervalSecs()
        {
            float intervalSecs;
            
            // If we're working with individual samples..
            if (_audioGridModelData.SampleMode == SampleMode.IndividualSamples)
            {
                // ..then work out how long it should take to play X many notes (i.e. playback points) at a given BPM
                float oneBeatDurationsSecs = 60f / _audioGridModelData.BPM;
                int noteCount = GetNumPlaybackPoints();
                intervalSecs = oneBeatDurationsSecs * noteCount;
                if (VERBOSE) { Debug.Log($"[VERBOSE] Calculated individual samples beat interval as {intervalSecs} seconds."); }
                return intervalSecs;
            }
            else // If we're using a single sliced sample then work out how long each note / playback-point is from that
            {
                int noteCount = GetNumPlaybackPoints();
                float slicedSampleLengthSecs = _audioGridModelData.SlicedSample.length;
                intervalSecs = slicedSampleLengthSecs / noteCount;
                if (VERBOSE) { Debug.Log($"[VERBOSE] Calculated sliced sample beat interval as {intervalSecs} seconds."); }
                return intervalSecs;
            }
        }
        

        /// <summary>
        /// Method to toggle the playhead direction between forwards and backwards.
        /// </summary>
        public void ReversePlayheadDirection()
        {
            _playheadDirection = _playheadDirection == PlayheadDirection.Forwards
                ? PlayheadDirection.Backwards
                : PlayheadDirection.Forwards;
        }

        /// <summary>
        /// Method to step the playhead forward or backward based on our playhead direction, and wrap around as required.
        /// </summary>
        public void StepPlayhead()
        {
            // Add or subtract 1 from the playhead position depending on our playhead direction
            _playheadPosition += (_playheadDirection == PlayheadDirection.Forwards) ? 1 : -1;
            if (VERBOSE) { Debug.Log("[VERBOSE] Playhead stepped to new position: " + _playheadPosition); }
            
            var numPlaybackPoints = GetNumPlaybackPoints();
            
            // Wrap around from the final note position to the first (1) if we should when moving forwards..
            if (_playheadPosition > numPlaybackPoints)
            {
                if (VERBOSE) { Debug.Log("[VERBOSE] Playhead wrapped around to position 1 going forwards."); }
                _playheadPosition = 1;
            }
            
            // ..or wrap around from the first to the last note position if moving backwards.
            if (_playheadPosition <= 0)
            {
                if (VERBOSE) { Debug.Log($"[VERBOSE] Playhead wrapped around to position {numPlaybackPoints} going backwards."); }
                _playheadPosition = numPlaybackPoints;
            }

            if (VERBOSE)
            {
                Debug.Log("[VERBOSE] Playhead not at position: " + _playheadDirection);
            }
        }

        /// <summary>
        /// Method to get how many playback points are available in this AudioGridModel based on our time signature, the
        /// numbers of bars to display, and whether or not we're using half-notes.
        /// </summary>
        /// <returns>The number of playback points in this AudioGrid.</returns>
        private int GetNumPlaybackPoints()
        {
            int beatCount;
            switch (_audioGridModelData.TimeSignature)
            {
                case TimeSignature.FourFour:
                    beatCount = 4 * _audioGridModelData.BarCount;
                    return _audioGridModelData.UseHalfNotes ? beatCount * 2 : beatCount;
                case TimeSignature.ThreeFour:
                    beatCount = 3 * _audioGridModelData.BarCount;
                    return _audioGridModelData.UseHalfNotes ? beatCount * 2 : beatCount;
                default:
                    Debug.LogWarning("Unknown TimeSignature: " + _audioGridModelData.TimeSignature + " - returning details for a FourFour time signature as a fallback.");
                    // We'll return the details for a FourFour time signature as a safe fallback
                    beatCount = 4 * _audioGridModelData.BarCount;
                    return _audioGridModelData.UseHalfNotes ? beatCount * 2 : beatCount;
            }
        }

        public void ResetPlayheadPosition() { _playheadPosition = 1; }

        public void PlaySamples()
        {
            if (VERBOSE)
            {
                Debug.Log($"[VERBOSE] Asked to play samples at position: {_playheadPosition} - Direction: {_playheadDirection}");
            }
            
            if (_audioGridModelData.SampleMode == SampleMode.IndividualSamples)
            {
                PlayIndividualSamples();
            }
            else // If we're using a single sliced sample
            {
                PlaySlicedSample();
            }
        }

        /// <summary>
        /// Method to play whatever individual samples we should based on the activated channel(s) and the current
        /// playhead position.
        /// </summary>
        private void PlayIndividualSamples()
        {
            if (VERBOSE) { Debug.Log("[VERBOSE] Playing individual samples at position: " + _playheadPosition); }
        }

        /// <summary>
        /// Method to play whatever slices of the sample we should based on the activated channel(s) and the current
        /// playhead position.
        /// </summary>
        private void PlaySlicedSample()
        {
            if (VERBOSE) { Debug.Log("[VERBOSE] Playing sliced sample at position: " + _playheadPosition); }
        }
    }
}