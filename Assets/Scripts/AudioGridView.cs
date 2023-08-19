using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace AudioGrid
{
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
            ConstructAudioGrid();
        }

        // Update is called once per frame
        void Update()
        {

        }

        private void ConstructAudioGrid()
        {
            
            int columnCount = _audioGridModel.NumPlaybackPoints;

            // We'll always start with 1 row because we need one to hold the direction control "bumper"
            int rowCount = 1;
            if (_audioGridModel.SampleMode == SampleMode.IndividualSamples)
            {
                rowCount += _audioGridModel.SampleCount;
            }
            
            
            
            // Create rows bottom-to-top..
            for (int y = 0; y < rowCount; ++y)
            {
                // ..where each row is created left to right.
                for (int x = 0; x < columnCount; ++x)
                {
                    // Work out where we should place it
                    var xPos = (x + 1) * 25f;
                    var yPos = (y + 1) * 25f;
                    var localPosition = new Vector3(xPos, yPos, 0f);

                    // Create the checkbox, parenting it to the UI Canvas transform
                    var cb = Instantiate(_checkboxPrefab, _uiCanvas.transform);

                    // Set the position
                    cb.transform.localPosition = localPosition;
                    
                    // Provide an onCheckedChanged handler
                    var toggle = cb.GetComponent<Toggle>();
                    if (!toggle) { throw new Exception("Could not find a Toggle component on checkbox prefab!"); }
                    
                    // Initially we want an empty grid so uncheck all the toggles
                    toggle.isOn = false;

                    // I don't think I even need this, lol! As the playhead moves and gets periodically evaluated - then
                    // the model will either play a sample or it won't!
                    
                    toggle.onValueChanged.AddListener(_audioGridModel.OnPlaybackPointValueChanged);




                    //var cb = Instantiate(_checkboxPrefab, position, Quaternion.identity);

                }
            }
            

        }

        private void ToggleValueChanged(Toggle t)
        {
            
        }
    }
}