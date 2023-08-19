namespace AudioGrid
{


    /// <summary>
    /// Possible operation modes for an AudioGrid.
    ///     - In SlicedSample mode we slice the sample up into the correct number of playback points (e.g, in FourFour
    ///       time with 2 bars this would be 8 playback points, so we would break the sample up into eighths),
    ///     - In IndividualSamples mode each row in the grid is assigned its own sample, and every time the playhead
    ///       comes across an active playback point in that row it plays the sample.
    /// </summary>
    public enum SampleMode
    {
        SlicedSample,
        IndividualSamples
    }

    /// <summary>
    /// The time signature used to calculate how many playback points there should be. This is used in combination with
    /// the number of bars a given AudioGrid should display, e.g., an AudioGrid using a FourFour time signature to
    /// display 3 bars would result in a total of 12 playback points.
    /// </summary>
    public enum TimeSignature
    {
        FourFour, // Standard rock/pop  - 1-2-3-4   1-2-3-4     1-2-3-4     etc.
        ThreeFour // Triplets           - 1-2-3     1-2-3       1-2-3       etc.   
    }

    /// <summary>
    /// Which direction the playhead should move when going from one playback point to the next.
    ///
    /// Note: When the playhead is on the last playback point (rightmost) and moves forward it wraps around back to the
    /// first playback point (leftmost).
    /// </summary>
    public enum PlayheadDirection
    {
        Forwards, // Regular "forwards" playback moves the playhead left-to-right..
        Backwards // ..while "backwards" playback moves the playhead right-to-left.
    }

    public enum PlaybackMode
    {
        Playing,
        Stopped
    }

    /// <summary>
    /// Policy for how we should handle any empty playback points when there is a sample playing. We can either allow
    /// the sample to keep playing (this won't happen for sliced samples, but may for longer 'individual' samples), or
    /// we can stop it.
    /// </summary>
    public enum EmptyPlaybackPointPolicy
    {
        AllowSamplePlaybackToContinue,
        StopSamplePlayback
    }

}