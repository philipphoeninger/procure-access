// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Platform.Contracts.Email;

/// <summary>
/// One e-mail of a message type of ARCHITECTURE C71: the recipient and the values its text needs,
/// nothing more (PRV-11). Classes rather than records on purpose: a record's <c>ToString</c> prints
/// every value, so logging a message would log the recipient and the link with its token.
/// </summary>
/// <remarks>
/// The two product-request types (<c>email.productRequest.*</c>) come with the step that sends them
/// (owner decision S5-11 2a).
/// </remarks>
public abstract class EmailMessage
{
    private protected EmailMessage(string recipient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipient);
        Recipient = recipient;
    }

    /// <summary>The address the e-mail goes to. Never logged above <c>Debug</c>.</summary>
    public string Recipient { get; }

    /// <summary>The name of the message type, safe to log.</summary>
    public string MessageType => GetType().Name;

    /// <inheritdoc/>
    public override string ToString() => MessageType;
}

/// <summary>Confirmation of the e-mail address after registration (<c>email.confirm.*</c>, R-AUTH-02).</summary>
public sealed class AddressConfirmationEmail : EmailMessage
{
    public AddressConfirmationEmail(string recipient, Uri link, int validHours)
        : base(recipient)
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(validHours);
        Link = link;
        ValidHours = validHours;
    }

    /// <summary>The confirmation link, written out in full.</summary>
    public Uri Link { get; }

    /// <summary>How many hours the link is valid (<c>{{hours}}</c>, 🔧 since S5-12a, UX copy U113).</summary>
    public int ValidHours { get; }
}

/// <summary>Password reset (<c>email.reset.*</c>, R-AUTH-04).</summary>
public sealed class PasswordResetEmail : EmailMessage
{
    public PasswordResetEmail(string recipient, Uri link, int validHours)
        : base(recipient)
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(validHours);
        Link = link;
        ValidHours = validHours;
    }

    /// <summary>The reset link, written out in full.</summary>
    public Uri Link { get; }

    /// <summary>How many hours the link is valid (<c>{{hours}}</c>).</summary>
    public int ValidHours { get; }
}

/// <summary>Notice to an address that already has an account (<c>email.alreadyRegistered.*</c>, R-AUTH-01).</summary>
public sealed class AlreadyRegisteredEmail(string recipient, Uri link) : EmailMessage(recipient)
{
    /// <summary>The link to sign-in or the password reset, written out in full.</summary>
    public Uri Link { get; } = link ?? throw new ArgumentNullException(nameof(link));
}

/// <summary>Invitation into an organisation (<c>email.invitation.*</c>, R-ORG-02).</summary>
public sealed class OrganisationInvitationEmail : EmailMessage
{
    public OrganisationInvitationEmail(string recipient, string organisationName, InvitationRole role, Uri link, int validDays)
        : base(recipient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(organisationName);
        ArgumentNullException.ThrowIfNull(link);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(validDays);
        if (!Enum.IsDefined(role))
        {
            throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown invitation role.");
        }

        OrganisationName = organisationName;
        Role = role;
        Link = link;
        ValidDays = validDays;
    }

    /// <summary>The name of the organisation (<c>{{org}}</c>), also in the subject.</summary>
    public string OrganisationName { get; }

    /// <summary>The role the invitation grants (<c>{{role}}</c>, the label of <c>org.members.role.*</c>).</summary>
    public InvitationRole Role { get; }

    /// <summary>The link that accepts the invitation, written out in full.</summary>
    public Uri Link { get; }

    /// <summary>How many days the invitation is valid (<c>{{days}}</c>).</summary>
    public int ValidDays { get; }
}

/// <summary>
/// <c>email.productRequest.accepted.*</c> (UX copy §5.17; SPEC R-CTR-04, R-ADM-02; S8-22a): the
/// product a user proposed is in the directory now, with the link to the experience report for it
/// (S51).
/// </summary>
public sealed class ProductRequestAcceptedEmail : EmailMessage
{
    public ProductRequestAcceptedEmail(string recipient, string productName, Uri link)
        : base(recipient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentNullException.ThrowIfNull(link);
        ProductName = productName;
        Link = link;
    }

    /// <summary>The name of the product as it was taken into the directory (<c>{{product}}</c>).</summary>
    public string ProductName { get; }

    /// <summary>The link to S51 for that product, written out in full.</summary>
    public Uri Link { get; }
}

/// <summary>
/// <c>email.productRequest.rejected.*</c> (UX copy §5.17; SPEC R-CTR-04, R-ADM-02; S8-22a): the
/// proposed product was not taken into the directory, with the administration's reason.
/// </summary>
public sealed class ProductRequestRejectedEmail : EmailMessage
{
    public ProductRequestRejectedEmail(string recipient, string productName, string reason)
        : base(recipient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ProductName = productName;
        Reason = reason;
    }

    /// <summary>The name of the product as it was proposed (<c>{{product}}</c>).</summary>
    public string ProductName { get; }

    /// <summary>The reason, one paragraph without a line break (<c>{{reason}}</c>).</summary>
    public string Reason { get; }
}

/// <summary>
/// The role named in an invitation e-mail; its label is <c>org.members.role.&lt;role&gt;</c>. The
/// organisation module maps its own role to it (S5-17).
/// </summary>
public enum InvitationRole
{
    /// <summary>„Verwalten“</summary>
    Owner,

    /// <summary>„Bearbeiten“</summary>
    Editor,

    /// <summary>„Lesen“</summary>
    Reader,
}

/// <summary>
/// <c>email.moderation.newCase.*</c> (UX copy §5.17; SPEC R-MOD-05, SD29; S9-12): an item of the
/// directory got its first open report. To the address of the moderation
/// (🔧 <c>Moderation:NotificationAddress</c>), with the kind of item, the product and the link to
/// the case — no reason, no description and nothing of the reporter.
/// </summary>
public sealed class ModerationNewCaseEmail : EmailMessage
{
    public ModerationNewCaseEmail(string recipient, ReportedItemKind kind, string productName, Uri link)
        : base(recipient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentNullException.ThrowIfNull(link);
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown kind of item.");
        }

        Kind = kind;
        ProductName = productName;
        Link = link;
    }

    /// <summary>What was reported (<c>{{kind}}</c>, the label of <c>contribute.mine.kind.*</c>).</summary>
    public ReportedItemKind Kind { get; }

    /// <summary>The product the item is about (<c>{{product}}</c>).</summary>
    public string ProductName { get; }

    /// <summary>The link to the case (S83), written out in full.</summary>
    public Uri Link { get; }
}

/// <summary>
/// To the author of an entry a moderator decided about (SPEC R-MOD-13, SD31; S9-13a): the base of
/// <see cref="ModerationEntryRestrictedEmail"/>, <see cref="ModerationEntryWithdrawnEmail"/> and
/// <see cref="ModerationEntryReinstatedEmail"/>. Each names the product and the moderator's
/// reason — never a reporter, an account or another profile. ⚖️ The texts are markers until the
/// legal review (SPEC R-MOD-17).
/// </summary>
public abstract class ModerationDecisionEmail : EmailMessage
{
    private protected ModerationDecisionEmail(string recipient, string productName, string reason)
        : base(recipient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ProductName = productName;
        Reason = reason;
    }

    /// <summary>The product the entry is about (<c>{{product}}</c>).</summary>
    public string ProductName { get; }

    /// <summary>The moderator's reason, one paragraph without a line break (<c>{{reason}}</c>).</summary>
    public string Reason { get; }
}

/// <summary><c>email.moderation.restricted.*</c>: the entry is no longer public; the link leads to the author's view of it (S54).</summary>
public sealed class ModerationEntryRestrictedEmail : ModerationDecisionEmail
{
    public ModerationEntryRestrictedEmail(string recipient, string productName, string reason, string contact, Uri link)
        : base(recipient, productName, reason)
    {
        ArgumentNullException.ThrowIfNull(contact);
        ArgumentNullException.ThrowIfNull(link);
        Contact = contact;
        Link = link;
    }

    /// <summary>Whom to write to (<c>{{contact}}</c>, 🔧 <c>Moderation:ContactAddress</c>); empty while the setting is.</summary>
    public string Contact { get; }

    /// <summary>The link to the author's own view of the entry (S54), written out in full.</summary>
    public Uri Link { get; }
}

/// <summary><c>email.moderation.withdrawn.*</c>: a moderator withdrew the entry; final, so no link.</summary>
public sealed class ModerationEntryWithdrawnEmail : ModerationDecisionEmail
{
    public ModerationEntryWithdrawnEmail(string recipient, string productName, string reason, string contact)
        : base(recipient, productName, reason)
    {
        ArgumentNullException.ThrowIfNull(contact);
        Contact = contact;
    }

    /// <summary>Whom to write to (<c>{{contact}}</c>, 🔧 <c>Moderation:ContactAddress</c>); empty while the setting is.</summary>
    public string Contact { get; }
}

/// <summary><c>email.moderation.reinstated.*</c>: the entry is public again; the link leads to its product page.</summary>
public sealed class ModerationEntryReinstatedEmail : ModerationDecisionEmail
{
    public ModerationEntryReinstatedEmail(string recipient, string productName, string reason, Uri link)
        : base(recipient, productName, reason)
    {
        ArgumentNullException.ThrowIfNull(link);
        Link = link;
    }

    /// <summary>The link to the product page that shows the entry again, written out in full.</summary>
    public Uri Link { get; }
}

/// <summary>
/// To a reporter whose report was closed (SPEC R-MOD-13; S9-13a):
/// <c>email.moderation.reportClosed.subject</c> and the body of its outcome,
/// <c>email.moderation.reportClosed.body.kept</c>, <c>.hidden</c> or <c>.withdrawnByAuthor</c>. It
/// names the product and the outcome — never the moderator's reason, the author or another
/// reporter. ⚖️ The texts are markers until the legal review (SPEC R-MOD-17).
/// </summary>
public sealed class ModerationReportClosedEmail : EmailMessage
{
    public ModerationReportClosedEmail(string recipient, ReportClosedOutcome outcome, string productName)
        : base(recipient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        if (!Enum.IsDefined(outcome))
        {
            throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Unknown outcome.");
        }

        Outcome = outcome;
        ProductName = productName;
    }

    /// <summary>How the report was closed: which body the e-mail has.</summary>
    public ReportClosedOutcome Outcome { get; }

    /// <summary>The product the reported item is about (<c>{{product}}</c>).</summary>
    public string ProductName { get; }
}

/// <summary>The outcomes a closed report can have (SPEC FA-18 „States of a report“).</summary>
public enum ReportClosedOutcome
{
    /// <summary>The item stays as it is.</summary>
    Kept,

    /// <summary>The item is no longer public: restricted or withdrawn by a moderator.</summary>
    Hidden,

    /// <summary>The author withdrew the item first (sent from S9-13b on).</summary>
    WithdrawnByAuthor,
}

/// <summary>The kinds of item a report can name, as „Meine Beiträge“ names them; a counter-statement joins with S9-16.</summary>
public enum ReportedItemKind
{
    ProjectEntry,
    TestResult,
    ExperienceReport,
}
