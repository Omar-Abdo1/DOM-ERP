using System.Text.Json;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class CustomFieldDefinition : BaseEntity , ITenantEntity
{
    public Guid CompanyId { get; set; }
    public CustomFieldEntityType EntityType { get; set; } 
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public CustomFieldDataType DataType { get; set; }
    public bool IsRequired { get; set; }
    public string? DefaultValue { get; set; }
    public JsonDocument? OptionsJson { get; set; }
    public JsonDocument? ValidationJson { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}