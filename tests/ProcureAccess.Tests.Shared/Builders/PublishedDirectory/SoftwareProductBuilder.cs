// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Tests.Shared.Builders.PublishedDirectory;

/// <summary>Builds a <see cref="SoftwareProduct"/>: „Beispiel Office“ of „Beispiel GmbH“ unless a test says otherwise.</summary>
internal sealed class SoftwareProductBuilder : Builder<SoftwareProduct>
{
    private string _name = "Beispiel Office";
    private string? _vendorName = "Beispiel GmbH";
    private string? _websiteUrl = "https://example.invalid/office";
    private DateTimeOffset _createdAt = DirectoryData.DefaultPublishedAt;

    public SoftwareProductBuilder Named(string name)
    {
        _name = name;
        return this;
    }

    public SoftwareProductBuilder ByVendor(string? vendorName)
    {
        _vendorName = vendorName;
        return this;
    }

    public SoftwareProductBuilder WithWebsite(string? websiteUrl)
    {
        _websiteUrl = websiteUrl;
        return this;
    }

    public SoftwareProductBuilder CreatedAt(DateTimeOffset createdAt)
    {
        _createdAt = createdAt;
        return this;
    }

    public override SoftwareProduct Build() => SoftwareProduct.Create(_name, _vendorName, _websiteUrl, _createdAt);
}
