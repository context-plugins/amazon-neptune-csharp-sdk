using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ActionCopyDbClusterParameterGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "CopyDBClusterParameterGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// The identifier or Amazon Resource Name (ARN) for the source DB cluster parameter group. For information about creating an ARN, see Constructing an Amazon Resource Name (ARN). Constraints: Must specify a valid DB cluster parameter group. Must specify a valid DB cluster parameter group identifier, for example my-db-cluster-param-group, or a valid ARN. The source DB cluster parameter group must be in the same Amazon Region as the copy. Neptune does not support cross-Region copying of parameter groups.
    /// </summary>
    [JsonPropertyName("SourceDBClusterParameterGroupIdentifier")]
    public required string SourceDbClusterParameterGroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier for the copied DB cluster parameter group. Constraints: Cannot be null, empty, or blank Must contain from 1 to 255 letters, numbers, or hyphens First character must be a letter Cannot end with a hyphen or contain two consecutive hyphens Example: my-cluster-param-group1
    /// </summary>
    [JsonPropertyName("TargetDBClusterParameterGroupIdentifier")]
    public required string TargetDbClusterParameterGroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the copied DB cluster parameter group.
    /// </summary>
    [JsonPropertyName("TargetDBClusterParameterGroupDescription")]
    public required string TargetDbClusterParameterGroupDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags to be assigned to the copied DB cluster parameter group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCopyDbClusterParameterGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && SourceDbClusterParameterGroupIdentifier.ValueEquals(other.SourceDbClusterParameterGroupIdentifier)
            && TargetDbClusterParameterGroupIdentifier.ValueEquals(other.TargetDbClusterParameterGroupIdentifier)
            && TargetDbClusterParameterGroupDescription.ValueEquals(other.TargetDbClusterParameterGroupDescription)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(SourceDbClusterParameterGroupIdentifier);
        hash.AddValue(TargetDbClusterParameterGroupIdentifier);
        hash.AddValue(TargetDbClusterParameterGroupDescription);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
