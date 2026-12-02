// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// One app type of a version's context (ARCHITECTURE C32), by its catalog key. The context belongs
/// to the statement, never to the product. Created by <see cref="PublishedEntryVersion.StateContext"/>;
/// immutable with its version (PUB-13).
/// </summary>
internal sealed class PublishedEntryAppType
{
    private PublishedEntryAppType()
    {
    }

    internal PublishedEntryAppType(Guid versionId, string appTypeKey)
    {
        PublishedEntryVersionId = versionId;
        AppTypeKey = Text.Required(appTypeKey, Text.ValueKeyMaxLength, nameof(appTypeKey));
    }

    public Guid PublishedEntryVersionId { get; private set; }

    public string AppTypeKey { get; private set; } = null!;
}

/// <summary>
/// One use case of a version's context (ARCHITECTURE C32, C57), by its catalog key: Flow B at most
/// one, Flow E any number, Flow D none (factory rules). Immutable with its version (PUB-13).
/// </summary>
internal sealed class PublishedEntryUseCase
{
    private PublishedEntryUseCase()
    {
    }

    internal PublishedEntryUseCase(Guid versionId, string useCaseTemplateKey)
    {
        PublishedEntryVersionId = versionId;
        UseCaseTemplateKey = Text.Required(useCaseTemplateKey, Text.ValueKeyMaxLength, nameof(useCaseTemplateKey));
    }

    public Guid PublishedEntryVersionId { get; private set; }

    public string UseCaseTemplateKey { get; private set; } = null!;
}
