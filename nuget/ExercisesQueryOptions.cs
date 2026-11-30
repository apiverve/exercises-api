using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.Exercises
{
    /// <summary>
    /// Query options for the Exercises API
    /// </summary>
    public class ExercisesQueryOptions
    {
        /// <summary>
        /// The muscle group to get exercises for. Optional when name or equipment is given; everyday names abs, core, back, legs, arms, quads, hams, delts and pecs cover their muscle groups
        /// </summary>
        [JsonProperty("muscle")]
        public string Muscle { get; set; }

        /// <summary>
        /// The name of the exercise to get information about; hyphens, spaces and plurals don't matter (pull up, pull-up and pullups all match)
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// The equipment used for the exercise
        /// </summary>
        [JsonProperty("equipment")]
        public string Equipment { get; set; }
    }
}
