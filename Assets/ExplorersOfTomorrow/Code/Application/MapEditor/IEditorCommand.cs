namespace ExplorersOfTomorrow.Application.MapEditor
{
    /// <summary>
    /// Reversible map editor command contract for Undo/Redo history.
    /// </summary>
    public interface IEditorCommand
    {
        void Execute();
        void Undo();
    }
}

