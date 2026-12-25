using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Inventory.RegisterOrUpdate;

public sealed record RegisterOrUpdateItemStockCommand(int ItemId, int VaultId, string Name, decimal Length, decimal Width, decimal Height, decimal Carat, int Stock);
