using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Enum;

namespace AgendaforgeApp.Models.Enums;

/// <summary>
/// Trigger event names accepted by POST /api/v1/hooks and GET /api/v1/triggers/{event}/sample.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WebhookEventEnum>))]
public sealed class WebhookEventEnum : OpenStringEnum<WebhookEventEnum>
{
    private WebhookEventEnum(string value) : base(value)
    {
    }

    public static readonly WebhookEventEnum ContactAdded = new("contact.added");

    public static readonly WebhookEventEnum ContactAddedToEvent = new("contact.added_to_event");

    public static readonly WebhookEventEnum ContactUpdated = new("contact.updated");

    public static readonly WebhookEventEnum ContactRemoved = new("contact.removed");

    public static readonly WebhookEventEnum SponsorAdded = new("sponsor.added");

    public static readonly WebhookEventEnum SponsorUpdated = new("sponsor.updated");

    public static readonly WebhookEventEnum SponsorRemoved = new("sponsor.removed");

    public static readonly WebhookEventEnum SessionAdded = new("session.added");

    public static readonly WebhookEventEnum SessionUpdated = new("session.updated");

    public static readonly WebhookEventEnum SessionRemoved = new("session.removed");

    public static readonly WebhookEventEnum SpeakerConfirmed = new("speaker.confirmed");

    public static readonly WebhookEventEnum SpeakerDeclined = new("speaker.declined");

    public static readonly WebhookEventEnum SubmissionCreated = new("submission.created");

    public static readonly WebhookEventEnum SubmissionStatusChanged = new("submission.status_changed");

    public static readonly WebhookEventEnum ReviewCompleted = new("review.completed");

    public static readonly WebhookEventEnum EventPublished = new("event.published");

    public TResult Match<TResult>(Func<TResult> onContactAdded,
        Func<TResult> onContactAddedToEvent,
        Func<TResult> onContactUpdated,
        Func<TResult> onContactRemoved,
        Func<TResult> onSponsorAdded,
        Func<TResult> onSponsorUpdated,
        Func<TResult> onSponsorRemoved,
        Func<TResult> onSessionAdded,
        Func<TResult> onSessionUpdated,
        Func<TResult> onSessionRemoved,
        Func<TResult> onSpeakerConfirmed,
        Func<TResult> onSpeakerDeclined,
        Func<TResult> onSubmissionCreated,
        Func<TResult> onSubmissionStatusChanged,
        Func<TResult> onReviewCompleted,
        Func<TResult> onEventPublished,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContactAdded => onContactAdded(),
            _ when this == ContactAddedToEvent => onContactAddedToEvent(),
            _ when this == ContactUpdated => onContactUpdated(),
            _ when this == ContactRemoved => onContactRemoved(),
            _ when this == SponsorAdded => onSponsorAdded(),
            _ when this == SponsorUpdated => onSponsorUpdated(),
            _ when this == SponsorRemoved => onSponsorRemoved(),
            _ when this == SessionAdded => onSessionAdded(),
            _ when this == SessionUpdated => onSessionUpdated(),
            _ when this == SessionRemoved => onSessionRemoved(),
            _ when this == SpeakerConfirmed => onSpeakerConfirmed(),
            _ when this == SpeakerDeclined => onSpeakerDeclined(),
            _ when this == SubmissionCreated => onSubmissionCreated(),
            _ when this == SubmissionStatusChanged => onSubmissionStatusChanged(),
            _ when this == ReviewCompleted => onReviewCompleted(),
            _ when this == EventPublished => onEventPublished(),
            _ => otherwise(Value)
        };

    public void Match(Action onContactAdded,
        Action onContactAddedToEvent,
        Action onContactUpdated,
        Action onContactRemoved,
        Action onSponsorAdded,
        Action onSponsorUpdated,
        Action onSponsorRemoved,
        Action onSessionAdded,
        Action onSessionUpdated,
        Action onSessionRemoved,
        Action onSpeakerConfirmed,
        Action onSpeakerDeclined,
        Action onSubmissionCreated,
        Action onSubmissionStatusChanged,
        Action onReviewCompleted,
        Action onEventPublished,
        Action<string> otherwise)
    {
        if (this == ContactAdded) onContactAdded();
        else if (this == ContactAddedToEvent) onContactAddedToEvent();
        else if (this == ContactUpdated) onContactUpdated();
        else if (this == ContactRemoved) onContactRemoved();
        else if (this == SponsorAdded) onSponsorAdded();
        else if (this == SponsorUpdated) onSponsorUpdated();
        else if (this == SponsorRemoved) onSponsorRemoved();
        else if (this == SessionAdded) onSessionAdded();
        else if (this == SessionUpdated) onSessionUpdated();
        else if (this == SessionRemoved) onSessionRemoved();
        else if (this == SpeakerConfirmed) onSpeakerConfirmed();
        else if (this == SpeakerDeclined) onSpeakerDeclined();
        else if (this == SubmissionCreated) onSubmissionCreated();
        else if (this == SubmissionStatusChanged) onSubmissionStatusChanged();
        else if (this == ReviewCompleted) onReviewCompleted();
        else if (this == EventPublished) onEventPublished();
        else otherwise(Value);
    }
}
