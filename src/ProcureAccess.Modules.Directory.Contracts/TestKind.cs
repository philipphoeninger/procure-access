// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>The kind of a published test evidence (ARCHITECTURE C46, C67). Stored by name.</summary>
public enum TestKind
{
    /// <summary>One of the catalog's test procedures, named by its key.</summary>
    Procedure,

    /// <summary>„Andere Prüfung“: a procedure outside the catalog, with its name.</summary>
    Other,

    /// <summary>„Eigene Prüfung ohne festes Verfahren“.</summary>
    Own,
}
