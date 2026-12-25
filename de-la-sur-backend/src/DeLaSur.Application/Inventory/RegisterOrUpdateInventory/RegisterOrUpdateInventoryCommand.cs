using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Inventory.RegisterOrUpdate;

public sealed record RegisterOrUpdateInventoryCommand(List<RegisterOrUpdateItemStockCommand> ItemStocks) : ICommand;
