namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with todo tasks.
/// </summary>
public class FakturoidTodosProxy : FakturoidEntityProxy {

    internal FakturoidTodosProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all current todos.
    /// </summary>
    /// <param name="since">The date since when todos are to be selected.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidTodo"/> instances.</returns>
    /// <remarks>The result may contain duplicate entities, if they are modified between requests for pages. In current version of API, there is no way to solve rhis.</remarks>
    public Task<IEnumerable<FakturoidTodo>> SelectAsync(DateTimeOffset? since = null, CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidTodo>("todos.json", new { since }, cancellationToken);

    /// <summary>
    /// Gets asynchronously paged list of current todos
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="since">The date since when todos are to be selected.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// List of <see cref="FakturoidTodo" /> instances.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Page must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidTodo>> SelectAsync(int page, DateTimeOffset? since = null, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Page must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidTodo>("todos.json", page, new { since }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Toggles the completion status of a todo task asynchronously.
    /// </summary>
    /// <param name="id">The ID of the todo task to toggle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated <see cref="FakturoidTodo"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidTodo> ToggleCompletion(int id, CancellationToken cancellationToken = default) => id < 1
        ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.")
        : await this.PostAsync<FakturoidTodo>($"todos/{id}/toggle_completion.json", cancellationToken: cancellationToken).ConfigureAwait(false);

}
