using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

using NaughtyAttributes;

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

        [SerializeField] private AudioSource _audioSource;
        
        public SampleMode SampleMode => _audioGridModelData.SampleMode;
        
        /// <summary>
        /// Synthesised list of slices samples used when the SampleMode is `SlicedSample`. This is only used when the
        /// sample mode is `SlicedSample` whereby we synthesize this data by taking the AudioGridModelData's sliced
        /// sample and slicing it up into however many sections we should, where each section can be triggered by its
        /// own channel.
        /// </summary>
        private List<AudioClip> _slicedSamples;
        
        /// <summary>
        /// How many individual samples are there? If the SampleMode is `IndividualSamples` we look at the count of
        /// individual samples stored in the AudioGridModelData, otherwise we look at the count of our synthesised
        /// list of sliced samples. 
        /// </summary>
        public int SampleCount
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

        /// <summary>
        /// Flag to control whether we output verbose operational details or not at runtime.
        /// </summary>
        private bool VERBOSE = true;

        

        private void Start()
        {
            if (!_audioGridModelData)
            {
                Debug.LogError("No AudioGridModelData instance attached to AudioGridModel - aborting.");
                return;
            }
            
            // Slice the samples if we're in sliced sample mode
            if (SampleMode == SampleMode.SlicedSample) { CreateSlicedSamples(); }
        }

        private void CreateSlicedSamples()
        {
            _slicedSamples = new List<AudioClip>();

            var sample = _audioGridModelData.SlicedSample;
            
            Debug.Log("Sample length in seconds is: " + sample.length);
            
            int numChannels = sample.channels;
            int frequency = sample.frequency;
            var totalSamples = sample.samples;
            Debug.Log($"Sample has {numChannels} channels and frequency is: {frequency}");
            Debug.Log("Total sample count is : " + totalSamples);
            
            var numPlaybackPoints = GetNumPlaybackPoints();
            Debug.Log("We think we should use this many playback points: " + numPlaybackPoints);

            var samplesPerSlice = totalSamples / numPlaybackPoints;
            Debug.Log("Which would make it this many samples per slice: " + samplesPerSlice);

            //int sampleDataSize = totalSamples * numChannels;
            //float[] allSampleData = new float[sampleDataSize];
            //sample.GetData(allSampleData, 0);
            
            //int sliceDataSize = (totalSamples * numChannels) / numPlaybackPoints;

            int sliceFloatCount = samplesPerSlice * numChannels; //(totalSamples * numChannels) / numPlaybackPoints;
            
            Debug.Log("Which as floats (due to channels) is this many floats per slice: " + sliceFloatCount);

            for (int i = 0; i < numPlaybackPoints; ++i)
            {
                string name = "slice_" + i;
                
                float[] sliceSampleData = new float[sliceFloatCount];
                int offsetInSamples = samplesPerSlice * i; // IMPORTANT: The offset is in SAMPLES not in FLOATS!
                int endInSamples = samplesPerSlice * (i + 1);
                
                Debug.Log($"Slice {i} starts at: {offsetInSamples} samples and ends at {endInSamples} samples.");
                
                sample.GetData(sliceSampleData, offsetInSamples);
                
                var slicedClip = AudioClip.Create(name, samplesPerSlice, numChannels, frequency, false);
                slicedClip.SetData(sliceSampleData, 0);
                
                _slicedSamples.Add(slicedClip);
            }

            // DEBUG: Test that the slices sound sane
            //StartCoroutine(nameof(TestSampleSlices));
        }

        /// <summary>
        /// DEBUG method to just play each generated slice of a single sample to check if it sounds right.
        /// </summary>
        /// <returns></returns>
        private IEnumerator TestSampleSlices()
        {
            int numSlicedSamples = _slicedSamples.Count;
            for (int i = 0; i < numSlicedSamples; ++i)
            {
                _audioSource.PlayOneShot(_slicedSamples[i]);
                yield return new WaitForSeconds(1.5f);
            }
        }
        
        /// <summary>
        /// Event handler for when a checkbox is checked on unchecked.
        /// </summary>
        /// <param name="value"></param>
        public void OnPlaybackPointValueChanged(bool value)
        {
            Debug.Log(value
                ? "Checked some checkbox! Which one? Like a deer with no eyes - no idea!"
                : "Unchecked some checkbox! Which one? Like a deer with no eyes and no legs - still no idea!");
        }
        

        /// <summary>
        /// Method to toggle the playmode between Playing and Stopped.
        /// Note: This is NOT the on-click handler for the play/stop button - that's in the controller!
        /// </summary>
        public void TogglePlayMode()
        {
            _playbackMode = _playbackMode == PlaybackMode.Playing
                ? PlaybackMode.Stopped
                : PlaybackMode.Playing;
        }

        /// <summary>
        /// Method to determine the interval between beats played at each playback point in seconds.
        /// </summary>
        /// <returns>The interval between beats played at each playback point in seconds.</returns>
        public float GetBeatIntervalSecs()
        {
            float intervalSecs;
            
            // If we're working with individual samples..
            if (SampleMode == SampleMode.IndividualSamples)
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
        /// Method to toggle the playhead direction between playing forwards and backwards.
        /// </summary>
        public void ReversePlayheadDirection()
        {
            _playheadDirection = _playheadDirection == PlayheadDirection.Forwards
                ? PlayheadDirection.Backwards
                : PlayheadDirection.Forwards;
        }

        /// <summary>
        /// Method to step the playhead forward or backward based on our playhead direction & wrap around as required.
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

        /// <summary>
        /// Method to reset the playhead to the initial position.
        /// </summary>
        public void ResetPlayheadPosition() { _playheadPosition = 1; }

        /// <summary>
        /// Method to play the samples at the current playhead position.
        /// </summary>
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