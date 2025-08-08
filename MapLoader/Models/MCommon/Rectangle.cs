using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MCommon
{
    /// <summary>
    /// <inheritdoc cref="JModels.JCommon.Rectangle"/>
    /// </summary>
    internal class Rectangle : Model
    {
        /// <summary>
        /// Initializes a <see cref="Rectangle"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="rectangle">The <see
        /// cref="JModels.JCommon.Rectangle"/> used to populate this
        /// Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Rectangle(ModelTree modelTree, JModels.JCommon.Rectangle? rectangle, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JCommon.Location, Location>(
                "At",
                rectangle?.At,
                new()
                {
                    IsRequired = true,
                    DocKey = "rectangle.at"
                }
            );

            AddField<int>(
                "Width",
                rectangle?.Width,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 1,
                    MinimumValue = 1,
                    DocKey = "rectangle.width"
                }
            );

            AddField<int>(
                "Height",
                rectangle?.Height,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 1,
                    MinimumValue = 1,
                    DocKey = "rectangle.height"
                }
            );
        }

        /// <summary>
        /// Helper method to iterate through each point in a <see
        /// cref="Rectangle"/> and invoke an <see cref="Action{T1, T2}"/> for
        /// the coordinates of each point.
        /// </summary>
        /// <param name="action">The <see cref="Action{T1, T2}"/> to invoke.
        /// For each point, the first argument is <c>x</c> and the second
        /// argument is <c>y</c>.</param>
        /// <param name="x">The <see cref="Rectangle"/>'s <c>X</c>.</param>
        /// <param name="y">The <see cref="Rectangle"/>'s <c>Y</c>.</param>
        /// <param name="width">The <see cref="Rectangle"/>'s
        /// <c>Width</c>.</param>
        /// <param name="height">The <see cref="Rectangle"/>'s
        /// <c>Height</c>.</param>
        public static void IterateAction(Action<int, int> action, int x, int y, int width, int height)
        {
            for (int i = x; i < x + width; i++)
            {
                for (int j = y; j < y + height; j++)
                {
                    action.Invoke(i, j);
                }
            }
        }
    }
}
