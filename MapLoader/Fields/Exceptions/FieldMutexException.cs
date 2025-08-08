namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents the existence of a Field that cannot coexist with another
    /// Field.
    /// </summary>
    internal class FieldMutexException : FieldException
    {
        private readonly string _paths;

        /// <summary>
        /// The paths of other Fields with the same <see
        /// cref="Schema.MutexKey"/> that already exist.
        /// </summary>
        public string Paths => _paths;

        /// <summary>
        /// Initializes a <see cref="FieldMutexException"/>.
        /// </summary>
        /// <param name="paths"><inheritdoc cref="Paths"/></param>
        public FieldMutexException(string paths) : base()
        {
            _paths = paths;
        }
    }
}
