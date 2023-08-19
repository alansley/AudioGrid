using System.Collections.Generic;

using UnityEngine;

using NaughtyAttributes;

namespace AudioGrid
{
    /// <summary>
    /// ScriptableObject class to describe a suite of data such as samples and modes that should be used by an
    /// AudioGridModel. Each AudioGridModel has precisely one instance of this AudioGridModelData class.
    /// </summary>
    [CreateAssetMenu(fileName = "AudioGridModelData", menuName = "Scriptable Objects/Audio Grid Model Data", order = 1)]
    public class AudioGridModelData : ScriptableObject
    {
        /// <summary>
        /// The mode that this AudioGrid operates in - either we slice a sample and spread the slices across channels,
        /// or we allow the user to provide samples for each channel individually.
        /// </summary>
        [SerializeField] private SampleMode _sampleMode = SampleMode.SlicedSample;
        public SampleMode SampleMode => _sampleMode;
        
        /// <summary>
        /// How many beats-per-minute should we use if we are in individual sample mode.
        /// Note: In SlicedSample mode we can derive this from the sample length and the number of playback points.
        /// </summary>
        [ShowIf(nameof(_sampleMode), SampleMode.IndividualSamples)]
        [SerializeField] private int _bpm = 100;
        public int BPM => _bpm;
        
        /// <summary>
        /// How many bars of music should be displayed? This affects how many playback-points we have based on the time
        /// signature (below). For example, 2 bars in a FourFour time signature would result in 8 playback points,
        /// unless `_useHalfNotes` is true in which case it would be 16.
        /// </summary>
        // TODO: This is COLUMNS!
        [SerializeField, Range(1, 4)] private int _barCount = 2;
        public int BarCount => _barCount;
        
        /// <summary>
        /// Whether we should include half-notes in our playback points. For example, a single bar in FourFour time
        /// would have 4 playback points with half-notes off (1-2-3-4) and 8 playback points with half-notes on
        /// (1-&-2-&-3-&-4-&).
        /// </summary>
        [SerializeField] private bool _useHalfNotes = false;
        public bool UseHalfNotes => _useHalfNotes;
        
        /// <summary>
        /// The time signature we should use. This affects how many playback-points we have in combination with the
        /// number of bars (above) worth of playback points we should display. For example, 2 bars in a ThreeFour time
        /// signature would result in 6 playback points.
        /// </summary>
        [SerializeField] private TimeSignature _timeSignature = TimeSignature.FourFour;
        public TimeSignature TimeSignature => _timeSignature;
        
        /// <summary>
        /// If a sample is still be playing when we reach the next playback point, should we allow it to keep playing or
        /// should we stop it?
        /// </summary>
        // TODO: Should this be for everything, or should it be per-channel?
        [SerializeField] private EmptyPlaybackPointPolicy _emptyPlaybackPointPolicy = EmptyPlaybackPointPolicy.AllowSamplePlaybackToContinue;
        public EmptyPlaybackPointPolicy EmptyPlaybackPointPolicy => _emptyPlaybackPointPolicy;
        
        /// <summary>
        /// Property to allow the user to provide a sample for us to slice up - only visible if we are using the
        /// `SlicedSample` AudioGridMode.
        /// </summary>
        [ShowIf(nameof(_sampleMode), SampleMode.SlicedSample)]
        [SerializeField] private AudioClip _slicedSample;
        public AudioClip SlicedSample => _slicedSample;
        
        /// <summary>
        /// Property to allow the user to provide a suite of custom samples, where each sample is assigned to its own
        /// channel - onl visible if we are using the `IndividualSamples` AudioGridMode.
        ///
        /// Note: If the AudioGridMode is `SlicedSample` then the AudioGridModel will ignore this field and construct
        /// its own list of sliced samples rather than using this (empty) one.
        /// </summary>
        [ShowIf(nameof(_sampleMode), SampleMode.IndividualSamples)]
        [SerializeField] private List<AudioClip> _individualSamples = new List<AudioClip>();
        public List<AudioClip> IndividualSamples => _individualSamples;
    }
}