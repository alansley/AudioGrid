using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

namespace AudioGrid
{
    /// <summary>
    /// View class to represent the visual aspect of an AudioGrid.
    /// </summary>
    public class AudioGridView : MonoBehaviour
    {
        /// <summary>
        /// The AudioGridModel for this View to manipulate.
        /// </summary>
        // TODO: I really don't like that we have to attach a model here AND in the controller - what would happen if
        // TODO: we attached different models to each? Nothing good! =/
        [SerializeReference] private AudioGridModel _audioGridModel;

        /// <summary>
        /// The prefab we use for each playback point - contains a Toggle (i.e., a checkbox).
        /// </summary>
        [SerializeField] private GameObject _checkboxPrefab;

        /// <summary>
        /// The checkbox prefab (above) must be drawn on a canvas, so this our reference to that.
        /// </summary>
        [SerializeField] private Canvas _uiCanvas;

        /// <summary>
        /// The holder which we parent all the toggles to in order to keep the hierarchy clean.
        /// </summary>
        [SerializeField] private Transform _toggleHolder;

        /// <summary>
        /// Material used for the active column in forward playback mode (checked toggles override this).
        /// </summary>
        [SerializeField] private Material _activeColumnForwardMaterial;

        /// <summary>
        /// Material used for the active column in backward playback mode (checked toggles override this).
        /// </summary>
        [SerializeField] private Material _activeColumnBackwardMaterial;

        /// <summary>
        /// Material used for all active cells on the currently active column.
        /// </summary>
        [SerializeField] private Material _activeCellBeingPlayedMaterial;

        /// <summary>
        /// Material used for all active cells on the currently active column.
        /// </summary>
        [SerializeField] private Material _activeCellNotBeingPlayedMaterial;

        /// <summary>
        /// Material used for all inactive cells.
        /// </summary>
        [SerializeField] private Material _inactiveColumnMaterial;

        /// <summary>
        /// Material used to draw inactive cells on the diagonal to provide user guidance.
        /// </summary>
        [SerializeField] private Material _diagonalGuidanceMaterial;

        /// <summary>
        /// Whether or not we should tick the bottom-left to top-right diagonal on startup, which would play any sliced
        /// sample "as normal".
        /// </summary>
        [SerializeField] private bool _startWithDiagonal = true;

        /// <summary>
        /// The 2D array of checkboxes used for each playback point.
        ///
        /// The top-most row, along [0..width, height] is the direction control channel - so even if there was only a
        /// single 'individual sample' we would have 2 rows - the sample and the direction control channel.
        /// </summary>
        private Toggle[,] _checkboxes;

        /// <summary>
        /// Unity Start hook.
        /// </summary>
        void Start()
        {
            if (_audioGridModel.SampleMode == SampleMode.IndividualSamples)
            {
                ConstructAudioGrid();
                _audioGridModel.AskViewWhichCheckboxesAreChecked += InterrogateCheckboxes;
            }
            else
            {
                StartCoroutine(nameof(WaitForSampleSlicingThenConstructAudioGrid));
            }
        }

        /// <summary>
        /// Event handler method bound to the AudioGridModel's `AskViewWhichCheckboxesAreChecked` event. We build up
        /// the list of active channels, and then we send it back to the Model for it to play the active channels
        /// identified.
        /// </summary>
        private void InterrogateCheckboxes()
        {
            //ResetAllCheckboxColours();
            UpdateCellColours();

            List<int> activeChannels = new List<int>();
            int xIndex = _audioGridModel.PlayheadPosition;
            for (int yIndex = 0; yIndex <= _audioGridModel.SampleCount; ++yIndex)
            {
                // If a toggle is on..
                if (_checkboxes[xIndex, yIndex].isOn)
                {
                    // ..and it's in the very top channel then reverse the playhead direction..
                    if (yIndex == _audioGridModel.SampleCount)
                    {
                        _audioGridModel.ReversePlayheadDirection();
                    }
                    else // ..otherwise add this channel to the active channels list we need to play samples on.
                    {
                        activeChannels.Add(yIndex);
                    }
                }
            }

            // Send the data back to the model for it to play the samples on the active channels
            _audioGridModel.PlaySamplesOnChannels(activeChannels);
        }

        /// <summary>
        /// Coroutine to wait until the sample slicing is complete (if we're in SlicedSample mode) before constructing
        /// the AudioGrid.
        /// </summary>
        IEnumerator WaitForSampleSlicingThenConstructAudioGrid()
        {
            while (!_audioGridModel.SlicedSamplesCreated) { yield return new WaitForSeconds(0.1f); }

            ConstructAudioGrid();
            _audioGridModel.AskViewWhichCheckboxesAreChecked += InterrogateCheckboxes;
        }

        private void ConstructAudioGrid()
        {
            int columnCount = _audioGridModel.NumPlaybackPoints;

            // Work out how many rows we need - we add 1 for the direction control channel
            int rowCount = _audioGridModel.SampleCount + 1;

            _checkboxes = new Toggle[columnCount, rowCount];

            // Create rows bottom-to-top..
            for (int y = 0; y < rowCount; ++y)
            {
                // ..where each row is created left to right.
                for (int x = 0; x < columnCount; ++x)
                {
                    // Work out where we should place it
                    var xPos = (x + 1) * 50f;
                    var yPos = (y + 1) * 40f;
                    var localPosition = new Vector3(xPos, yPos, 0f);

                    // Create the checkbox, parenting it to the UI Canvas transform
                    var checkboxGO = Instantiate(_checkboxPrefab, _toggleHolder); //_uiCanvas.transform);

                    // Name it & set the position
                    checkboxGO.name = $"Toggle_[{x + 1},{y}]";
                    checkboxGO.transform.localPosition = localPosition;

                    var toggle = checkboxGO.GetComponent<Toggle>();
                    if (!toggle) { throw new Exception("Could not find a Toggle component on checkbox prefab!"); }

                    // Initially we want an empty grid so uncheck all the toggles
                    toggle.isOn = false;

                    // Looking at the diagonals..
                    if (x == y && y < rowCount - 1)
                    {
                        // ..set them to play if asked to.
                        if (_startWithDiagonal)
                        {
                            toggle.isOn = true;
                            var images = toggle.GetComponentsInChildren<Image>(true);
                            images[0].material = _activeCellNotBeingPlayedMaterial;
                        }
                        else // Otherwise set the diagonal guidance material
                        {
                            var images = toggle.GetComponentsInChildren<Image>(true);
                            images[0].material = _diagonalGuidanceMaterial;
                        }
                    }

                    // Assign the checkbox we created back to the element in the 2D array
                    _checkboxes[x, y] = toggle;
                }
            }
        }

        /// <summary>
        /// Method to set a different colour on the cells in the active column, as well as on each active cell in the
        /// active column.
        ///
        /// Note: This method gets called as we move the playhead, but it ALSO gets called `onValueChanged` for each
        /// toggle so that the right colour is displayed immediately rather than waiting for the playhead to move!
        /// </summary>
        public void UpdateCellColours()
        {
            int columnCount = _audioGridModel.NumPlaybackPoints; // X
            int rowCount = _audioGridModel.SampleCount + 1;      // Y
            
            // Hit rows bottom-to-top..
            for (int y = 0; y < rowCount; ++y)
            {
                // ..and each column left-to-right.
                for (int x = 0; x < columnCount; ++x)
                {
                    // Grab the toggle and the images on it (both the background and the 'checkmark')
                    var toggle = _checkboxes[x, y];
                    if (toggle == null) { continue; }

                    var images = toggle.GetComponentsInChildren<Image>(true);

                    // If this column is the current playhead position
                    if (x == _audioGridModel.PlayheadPosition)
                    {
                        // Set the background material separately for cells which will play audio and those that won't
                        foreach (var image in images)
                        {
                            var activeColumnMaterial = _audioGridModel.PlayheadDirection == PlayheadDirection.Forwards ? _activeColumnForwardMaterial : _activeColumnBackwardMaterial;
                            image.material = toggle.isOn ? _activeCellBeingPlayedMaterial : activeColumnMaterial;
                        }
                    }
                    else // Else for all other cells which are NOT on the active column
                    {

                        foreach (var image in images)
                        {
                            image.material = (x != y && y < rowCount - 1) ? _inactiveColumnMaterial : _diagonalGuidanceMaterial;

                            if (toggle.isOn) { image.material = _activeCellNotBeingPlayedMaterial; }
                        }
                    }
                }
            }
        }

    } // End of class

} // End of namespace 