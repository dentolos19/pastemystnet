namespace PasteMystNet;

public partial class PasteMystClient
{
    /// <summary>
    /// Gets the paste by its ID. Requires authorization if you're accessing a private paste.
    /// </summary>
    public Task<PasteMystPaste> GetPasteAsync(string id)
    {
        return GetPasteAsync(id, CancellationToken.None);
    }

    /// <inheritdoc cref="GetPasteAsync(string)"/>
    public Task<PasteMystPaste> GetPasteAsync(string id, CancellationToken cancellationToken)
    {
        return SendAsync<PasteMystPaste>(HttpMethod.Get, $"paste/{Escape(id)}", cancellationToken);
    }

    /// <summary>
    /// Creates a new paste.
    /// </summary>
    public Task<PasteMystPaste> CreatePasteAsync(PasteMystPasteForm form)
    {
        return CreatePasteAsync(form, CancellationToken.None);
    }

    /// <inheritdoc cref="CreatePasteAsync(PasteMystPasteForm)"/>
    public async Task<PasteMystPaste> CreatePasteAsync(PasteMystPasteForm form, CancellationToken cancellationToken)
    {
        return await SendAsync<PasteMystPaste>(HttpMethod.Post, "paste", cancellationToken, form.ToJson())
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Edits a paste. Requires authorization.
    /// The API only edits or removes existing pasties, and rejects a form with a new one.
    /// </summary>
    public Task<PasteMystPaste> EditPasteAsync(PasteMystEditForm form)
    {
        return EditPasteAsync(form, CancellationToken.None);
    }

    /// <inheritdoc cref="EditPasteAsync(PasteMystEditForm)"/>
    public async Task<PasteMystPaste> EditPasteAsync(PasteMystEditForm form, CancellationToken cancellationToken)
    {
        return await SendAsync<PasteMystPaste>(
            HttpMethod.Patch,
            $"paste/{Escape(form.Id)}",
            cancellationToken,
            form.ToJson()
        ).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a paste. Requires authorization.
    /// </summary>
    public Task DeletePasteAsync(string id)
    {
        return DeletePasteAsync(id, CancellationToken.None);
    }

    /// <inheritdoc cref="DeletePasteAsync(string)"/>
    public Task DeletePasteAsync(string id, CancellationToken cancellationToken)
    {
        return SendAsync(HttpMethod.Delete, $"paste/{Escape(id)}", cancellationToken);
    }
}
