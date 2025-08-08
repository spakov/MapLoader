using System;
using System.Collections.Generic;

namespace MapLoader.JModels
{
    /// <summary>
    /// The base class for each <c>JModel</c>, which are used as a bridge
    /// from JSON configuration to the models and fields used by the mod.
    /// </summary>
    /// <remarks>
    /// <para>Each <c>JModel</c> should contain each of the relevenant
    /// fields associated with a configuration file's JSON fields. Each field
    /// should have type <see cref="object"/>? and be initialized to
    /// <c>null</c>.</para>
    /// <para>JSON models embedded within a model are acceptable as well. These
    /// must be a <c>JModel</c> and should be of the appropriate
    /// <see cref="Nullable{T}"/> type.</para>
    /// <para>Lists of models can be defined as <see cref="List{T}"/> of the
    /// appropriate <c>JModel</c> type and should also be
    /// <see cref="Nullable{T}"/>.</para>
    /// </remarks>
    public abstract class JModel
    {
    }
}
