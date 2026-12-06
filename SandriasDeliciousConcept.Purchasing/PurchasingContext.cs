using System;
using System.Collections.Generic;
using System.Text;
using SandriasDeliciousConcept.Contracts;

namespace SandriasDeliciousConcept.Purchasing;

// Set by the main menu before Purchasing opens. Purchasing reaches the other modules
// only through the interfaces in Contracts, never through their projects.
public static class PurchasingContext
{
    public static IInventoryService? Inventory { get; set; }
    public static IRequisitionService? Requisition { get; set; }
}
