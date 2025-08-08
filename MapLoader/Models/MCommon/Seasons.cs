using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;
using System.Collections.Generic;

namespace MapLoader.Models.MCommon
{
    /// <summary>
    /// <inheritdoc cref="JModels.JCommon.Seasons"/>
    /// </summary>
    internal class Seasons : Model
    {
        /// <summary>
        /// Initializes a <see cref="Seasons"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="season">The <see
        /// cref="JModels.JCommon.Seasons"/> used to populate this
        /// Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Seasons(ModelTree modelTree, JModels.JCommon.Seasons? season, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
              "Spring",
              season?.Spring,
              new()
              {
                  IsRequired = false,
                  DefaultValue = false,
                  DocKey = "season.spring"
              }
            );

            AddField<bool>(
                "Summer",
                season?.Summer,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = "season.summer"
                }
            );

            AddField<bool>(
                "Fall",
                season?.Fall,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = "season.fall"
                }
            );

            AddField<bool>(
                "Winter",
                season?.Winter,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = "season.winter"
                }
            );
        }

        /// <summary>
        /// Produces a string suitable for use with game state queries.
        /// </summary>
        /// <param name="format">A format string to use as the return value,
        /// replacing <c>{0}</c> with the appended season names, if any season
        /// is true.</param>
        /// <param name="allFalse">A string to use as the return value if all
        /// seasons are false.</param>
        /// <param name="spring">The <see cref="Seasons"/>'s
        /// <c>spring</c>.</param>
        /// <param name="summer">The <see cref="Seasons"/>'s
        /// <c>summer</c>.</param>
        /// <param name="fall">The <see cref="Seasons"/>'s
        /// <c>fall</c>.</param>
        /// <param name="winter">The <see cref="Seasons"/>'s
        /// <c>winter</c>.</param>
        /// <returns></returns>
        public static string ToGameStateQuery(string format, string allFalse, bool spring, bool summer, bool fall, bool winter)
        {
            if (!(spring || summer || fall || winter))
            {
                return allFalse;
            }

            List<string> seasons = new();

            if (spring)
            {
                seasons.Add("spring");
            }

            if (summer)
            {
                seasons.Add("summer");
            }

            if (fall)
            {
                seasons.Add("fall");
            }

            if (winter)
            {
                seasons.Add("winter");
            }

            return string.Format(format, string.Join(' ', seasons));
        }
    }
}
