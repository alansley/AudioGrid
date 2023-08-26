using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using NaughtyAttributes;
using Unity.VisualScripting;
using UnityEngine.Serialization;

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

        // We clone this cunt to put it into the _channelAudioSources list below
        [FormerlySerializedAs("_audioSource")] [SerializeField] private AudioSource _audioSourceBase;

        [SerializeField] private List<AudioSource> _channelAudioSources = new List<AudioSource>();
        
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
        private int _numPlaybackPoints;
        public int NumPlaybackPoints => _numPlaybackPoints;

        /// <summary>
        /// The position of the playhead (i.e., which column it is in).
        /// Note: To make life easy on ourselves we use this as the X index in the 2D array of [X,y] playback points so
        /// it starts as 0 and ends at (num-playback-points - 1). We can just bump the value on the View to make life
        /// easier on the user (no-one likes column 0..7 as 8 things etc.).
        /// </summary>
        private int _playheadPosition = 0;

        public int PlayheadPosition => _playheadPosition;
        
        /// <summary>
        /// Whether this AudioGrid is currently playing or is stopped.
        /// </summary>
        private PlaybackMode _playbackMode = PlaybackMode.Stopped;
        public PlaybackMode PlaybackMode => _playbackMode;

        private PlayheadDirection _playheadDirection = PlayheadDirection.Forwards;

        /// <summary>
        /// Flag to keep track of whether or not we've finished creating our sliced samples.
        /// </summary>
        private bool _slicedSamplesCreated = false;
        public bool SlicedSamplesCreated => _slicedSamplesCreated;


        /// <summary>
        /// Events to trigger playing of sliced or individual samples. The AudioGridView listens for the events and uses
        /// them to know when it should instigate playing any samples.
        /// </summary>
        public event Action PlaySlicedSamples;
        public event Action PlayIndividualSamples;

        public event Action AskViewWhichCheckboxesAreChecked;
        
        /// <summary>
        /// Flag to control whether we output verbose operational details or not at runtime.
        /// </summary>
        private bool VERBOSE = true;

        /// <summary>
        /// Flag to control whether we output debug info regarding the sample slicing.
        /// </summary>
        private bool DEBUG = false;

        private void Start()
        {
            if (!_audioGridModelData)
            {
                Debug.LogError("No AudioGridModelData instance attached to AudioGridModel - aborting.");
                return;
            }
            
            _numPlaybackPoints = GetNumPlaybackPoints();
            
            /*
            // Create all our audio sources from the "base" version
            int emergencyExitCount = 0;
            for (int i = 0; i < _numPlaybackPoints; ++i)
            {
                ++emergencyExitCount;
                
                var audioSourceCloneGO = Instantiate(_audioSourceBase.gameObject);
                var audioSourceClone = audioSourceCloneGO.GetComponent<AudioSource>();
                if (!audioSourceClone)
                {
                    Debug.LogWarning("Couldn't find AudioSource in audioSourceCloneGO!");
                    
                }
                else
                {
                    Debug.LogWarning("ADDING CLONED AUDIOSOURCE! : " + i);
                    _channelAudioSources.Add(audioSourceClone);    
                }

                if (emergencyExitCount > 10)
                {
                    Debug.LogError("Nah, fuck this!");
                    break;
                }
            }
            */
            
            // Created slices samples if we should
            if (SampleMode == SampleMode.SlicedSample) { CreateSlicedSamples(); }
            
            // Only when we've created the slices samples
        }

        /// <summary>
        /// Method to slice a sample into sections based on how many playback points we should use.
        /// </summary>
        private void CreateSlicedSamples()
        {
            _slicedSamples = new List<AudioClip>();

            var sample = _audioGridModelData.SlicedSample;
            int numChannels = sample.channels;
            int frequency = sample.frequency;
            var totalSamples = sample.samples; // Note: Each sample is across however many channels we have, so for 2 channels each "sample" would hold the left & right data
            int samplesPerSlice = totalSamples / _numPlaybackPoints;
            int sliceFloatCount = samplesPerSlice * numChannels;
            
            if (DEBUG)
            {
                Debug.Log("Sample length in seconds is: " + sample.length);
                Debug.Log($"Sample has {numChannels} channels and frequency is: {frequency}Hz");
                Debug.Log("Total sample count is: " + totalSamples);
                Debug.Log("We think we should use this many playback points: " + _numPlaybackPoints);
                Debug.Log("Which would make it this many samples per slice: " + samplesPerSlice);
                Debug.Log("Which as floats (due to channels) is this many floats per slice: " + sliceFloatCount);
            }

            // TEMPORARY
            var recombinedData = new List<float>();
            
            // Loop that creates each slice
            for (int i = 0; i < _numPlaybackPoints; ++i)
            {
                string name = "slice_" + i;

                float[] sliceSampleData = new float[sliceFloatCount];
                int offsetInSamples = samplesPerSlice * i; // IMPORTANT: The offset is in SAMPLES not in FLOATS!
                int endInSamples = samplesPerSlice * (i + 1);

                if (DEBUG)
                {
                    Debug.Log($"Slice {i} starts at: {offsetInSamples} samples and ends at {endInSamples} samples.");
                }

                sample.GetData(sliceSampleData, offsetInSamples);
                
                // TEMPORARY
                foreach (var f in sliceSampleData) recombinedData.Add(f);

                var slicedClip = AudioClip.Create(name, samplesPerSlice, numChannels, frequency, false);
                slicedClip.SetData(sliceSampleData, 0);

                _slicedSamples.Add(slicedClip);
            }

            // We should hold off creating the grid of checkboxes until we've created all the sliced samples (otherwise
            // we won't know how many checkboxes go into the grid). Technically we could do it before the actual slicing
            // loop above, but... it feels wrong to say you've done it before you actually have.
            _slicedSamplesCreated = true;
            
            // DEBUG: Test that the slices sound sane
            if (DEBUG)
            {
                int sampleCount = recombinedData.Count / numChannels;
                var ac = AudioClip.Create("temp", sampleCount, numChannels, frequency, false);
                ac.SetData(recombinedData.ToArray(), 0);

                _audioSourceBase.PlayOneShot(ac);


                //StartCoroutine(nameof(TestSampleSlices));
            }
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
                _audioSourceBase.PlayOneShot(_slicedSamples[i]);
                yield return new WaitForSeconds(1.5f);
            }
        }
        
        // TODO: We don't need this - we just read the checkboxes as we go!
        /*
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
        */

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
        ///
        /// Note: Rather than storing this as a property we'll live-calculate it on demand when in Individual Samples
        /// mode so that the user can speed up or slow down the playhead movement while the app is running.
        ///
        /// Be Aware: The user is not allowed to adjust the BPM while in sliced sample mode. 
        /// </summary>
        /// <returns>The interval between beats played at each playback point in seconds.</returns>
        // TODO: This should probably be a pre-calculated property for sliced sample mode as we disallow BPM changes - maybe make it a `get` function w/ a tiny bit of logic 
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
            
            // Wrap around from the final note position to the first (1) if we should when moving forwards..
            if (_playheadPosition >= _numPlaybackPoints)
            {
                _playheadPosition = 0;
                if (VERBOSE) { Debug.Log($"[VERBOSE] Playhead wrapped around to position {_playheadPosition} going forwards."); }
            }
            
            // ..or wrap around from the first to the last note position if moving backwards.
            if (_playheadPosition < 0)
            {
                _playheadPosition = _numPlaybackPoints - 1;
                if (VERBOSE) { Debug.Log($"[VERBOSE] Playhead wrapped around to position {_playheadPosition} going backwards."); }
            }

            if (VERBOSE) { Debug.Log("[VERBOSE] Playhead now at position: " + _playheadDirection); }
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
        public void ResetPlayheadPosition() { _playheadPosition = 0; }

        /// <summary>
        /// Method to play the samples at the current playhead position. Instigated repeatedly by the Controller at the
        /// desired interval. 
        /// </summary>
        public void QueryViewForSamplesToPlay()
        {
            
            
            if (VERBOSE) { Debug.Log($"[VERBOSE] Querying for samples to play at position: {_playheadPosition} - Direction: {_playheadDirection}"); }
            
            AskViewWhichCheckboxesAreChecked?.Invoke();
            
            /*
            // Note: The AudioGridView holds the 2D array of toggles so it needs to be queried at this point
            if (_audioGridModelData.SampleMode == SampleMode.IndividualSamples)
            {
                PlayIndividualSamples?.Invoke();
            }
            else // If we're using a single sliced sample
            {
                PlaySlicedSamples?.Invoke();
            }
            */
        }

        /// <summary>
        /// Method to actually play the samples which is called by the AudioGridView in response to the above call to
        /// `QueryViewForSamplesToPlay`.
        /// </summary>
        /// <param name="channelsToPlay">An array of samples to play.</param>
        public void PlaySamplesOnChannels(List<int> activeChannels)
        {
            string s = DateTime.Now + ": Asked to play sample(s) on channel(s): ";
            foreach (var channel in activeChannels)
            {
                s += channel + " ";
                
                // THIS GETS FUCKING JITTERY!
                _audioSourceBase.PlayOneShot(_slicedSamples[channel]);
                
            }
            if (activeChannels.Count > 0) { Debug.LogWarning(s); }
        }

        /*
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
        private void PlaySlicedSamples()
        {
            if (VERBOSE) { Debug.Log("[VERBOSE] Playing sliced samples at position: " + _playheadPosition); }

            
            /
            // Look through each row on this column
            for (int y = 0; y < SampleCount; y++)
            {
                if
            }
        }
        */
    }
}