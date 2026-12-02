// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>
/// The published value of one criterion (ARCHITECTURE §5.5; the BIT inklusiv scale, §16.4.5). The
/// Directory has its own type: it never references the Workspace (ARC-02). Stored by name.
/// There is no value for „Damals nicht im Katalog“: that is a result of the projection
/// (CAT-04), never a stored row.
/// </summary>
public enum Fulfillment
{
    /// <summary>„Nicht eingeschätzt“: in the scope of the version, without a value (C43).</summary>
    Unknown,

    /// <summary>„Erfüllt“.</summary>
    Fulfilled,

    /// <summary>„Leichte Einschränkung“.</summary>
    SlightRestriction,

    /// <summary>„Einschränkung“.</summary>
    Restriction,

    /// <summary>„Barriere“.</summary>
    Barrier,

    /// <summary>„Blockade“.</summary>
    Blockade,

    /// <summary>„Nicht anwendbar“.</summary>
    NotApplicable,
}
