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

        [SerializeField] private Transform _toggleHolder;

        [SerializeField] private Material _activeColumnMaterial;

        [SerializeField] private Material _nonSelectedColumnMaterial;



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
            UpdateColoursForActiveColumn();

            List<int> activeChannels = new List<int>();
            int xIndex = _audioGridModel.PlayheadPosition;
            for (int yIndex = 0; yIndex < _audioGridModel.SampleCount; ++yIndex)
            {
                //Debug.Log("Looking at column: " + xIndex + " - row: " + yIndex);
                //if (_checkboxes == null) { Debug.LogWarning("_checkboxes is fuckn null!"); } else { Debug.LogWarning("_checkboxes is NOT null!"); }

                if (_checkboxes[xIndex, yIndex].isOn)
                {
                    activeChannels.Add(yIndex);
                }
            }

            // Send the data back to the model for it to play the samples on the active channels
            _audioGridModel.PlaySamplesOnChannels(activeChannels);
        }

        private void ResetAllCheckboxColours()
        {
            foreach (var cb in _checkboxes)
            {
                //cb.GetComponent<RectTransform>()

                //var transition = cb.GetComponent<Selectable.Transition>();
                //cb.GetComponent<Renderer>().material.color = Color.blue;
            }
        }

        /// <summary>
        /// Coroutine to wait until the sample slicing is complete (if we're in SlicedSample mode) before constructing
        /// the AudioGrid.
        /// </summary>
        IEnumerator WaitForSampleSlicingThenConstructAudioGrid()
        {
            while (!_audioGridModel.SlicedSamplesCreated)
            {
                yield return new WaitForSeconds(0.1f);
            }

            ConstructAudioGrid();
            _audioGridModel.AskViewWhichCheckboxesAreChecked += InterrogateCheckboxes;
        }

        // Update is called once per frame
        //void Update() { }

        private void ConstructAudioGrid()
        {

            int columnCount = _audioGridModel.NumPlaybackPoints;

            // Work out how many rows we need - we add 1 for the direction control channel
            int rowCount = _audioGridModel.SampleCount + 1;

            _checkboxes = new Toggle[columnCount, rowCount];

            /*
            if (_audioGridModel.SampleMode == SampleMode.IndividualSamples)
            {
                rowCount += _audioGridModel.SampleCount;
            }
            else
            {
                rowCount += _audioGridModel
            }
            */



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

                    checkboxGO.name = $"Toggle_[{x + 1},{y}]";



                    // Set the position
                    checkboxGO.transform.localPosition = localPosition;

                    // Provide an onCheckedChanged handler
                    var toggle = checkboxGO.GetComponent<Toggle>();
                    if (!toggle)
                    {
                        throw new Exception("Could not find a Toggle component on checkbox prefab!");
                    }

                    /*
                    if (x == 0)
                    {
                        var images = toggle.GetComponentsInChildren<Image>();
                        Debug.Log("!!!!!!!!!!!!!!" + images[0].transform.parent.gameObject.name);

                        foreach (var image in images)
                        {
                            image.material = _activeColumnMaterial;
                        }
                    }
                    */

                    // Initially we want an empty grid so uncheck all the toggles
                    toggle.isOn = false;

                    // I don't think I even need this, lol! As the playhead moves and gets periodically evaluated - then
                    // the model will either play a sample or it won't!

                    toggle.onValueChanged.AddListener(_audioGridModel.OnPlaybackPointValueChanged);


                    _checkboxes[x, y] = toggle;
                }
            }
        }




        public void UpdateColoursForActiveColumn()
        {
            int columnCount = _audioGridModel.NumPlaybackPoints; // X
            int rowCount = _audioGridModel.SampleCount + 1; // Y

            // Create rows bottom-to-top..
            for (int y = 0; y < rowCount; ++y)
            {
                // ..where each row is created left to right.
                for (int x = 0; x < columnCount; ++x)
                {
                    var toggle = _checkboxes[x, y];
                    var images = toggle.GetComponentsInChildren<Image>();

                    if (x == _audioGridModel.PlayheadPosition)
                    {
                        Debug.Log("!!!!!!!!!!!!!!" + images[0].transform.parent.gameObject.name);

                        foreach (var image in images)
                        {
                            //image.material = _activeColumnMaterial;
                            image.color = Color.green; //material = _activeColumnMaterial;
                        }
                    }
                    else
                    {
                        foreach (var image in images)
                        {
                            //image.material = _nonSelectedColumnMaterial;
                            image.color = Color.white;//material = _nonSelectedColumnMaterial;
                        }
                    }
                }
            }
        }


    } // End of class

} // End of namespace