import { effect, Service, signal } from '@angular/core';

const SHOW_PURCHASE_PRICES_KEY = 'stock.showPurchasePrices';

// Display preferences of the stock screens, kept in localStorage so that they survive
// navigation (list => edit => list) and page reloads.
// showPurchasePrices : purchase prices and VAT rates can be hidden when the screen is shown to a customer.
@Service()
export class StockDisplaySettings {
  public readonly showPurchasePrices = signal<boolean>(readBoolean(SHOW_PURCHASE_PRICES_KEY, true));

  constructor() {
    effect(() => writeBoolean(SHOW_PURCHASE_PRICES_KEY, this.showPurchasePrices()));
  }

  public toggleShowPurchasePrices() {
    this.showPurchasePrices.update((show) => !show);
  }
}

function readBoolean(key: string, defaultValue: boolean): boolean {
  try {
    const value = localStorage.getItem(key);
    return value === null ? defaultValue : value === 'true';
  } catch {
    return defaultValue;
  }
}

function writeBoolean(key: string, value: boolean) {
  try {
    localStorage.setItem(key, String(value));
  } catch {
    // Storage unavailable (private mode...) : the setting only lasts for the session.
  }
}
