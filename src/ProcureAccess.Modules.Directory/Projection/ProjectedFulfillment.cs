// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Projection;

/// <summary>
/// What a published statement says about one criterion of a criteria list (ARCHITECTURE §5.1;
/// CAT-03, CAT-04): one of the seven published levels, or that the statement's catalog release
/// did not have the criterion.
/// </summary>
/// <remarks>
/// <see cref="NotCoveredByThisRelease"/> is a value of its own and is never turned into
/// <see cref="Unknown"/> or <see cref="Blockade"/> (CAT-04): otherwise an honest older statement
/// would look worse than a newer one only because the catalog grew. It is a result of the
/// projection and is never stored — <see cref="Fulfillment"/> has no such value.
/// </remarks>
internal enum ProjectedFulfillment
{
    /// <summary>„Nicht eingeschätzt“: the statement's release has the criterion, the statement has no value for it.</summary>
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

    /// <summary>„Damals nicht im Katalog“: the statement's release has no criterion this one is compared with.</summary>
    NotCoveredByThisRelease,
}
