import { effect, Service, signal } from '@angular/core';
import { readStoredBoolean, writeStoredBoolean } from '@infrastructure/utilities/local-storage-utility';

const SHOW_PURCHASE_PRICES_KEY = 'stock.showPurchasePrices';

// Display preferences of the stock screens, kept in localStorage so that they survive
// navigation (list => edit => list) and page reloads.
// showPurchasePrices : purchase prices and VAT rates can be hidden when the screen is shown to a customer.
@Service()
export class StockDisplaySettings {

  //Create a bool signal with the default value from the localStorage
  private readonly _showPurchasePrices = signal<boolean>(readStoredBoolean(SHOW_PURCHASE_PRICES_KEY, true));
  //Only give signal read access to avoid using signal.Set() from outside.
  public readonly showPurchasePrices = this._showPurchasePrices.asReadonly();

  constructor() {
    //Register a function that is executed a first time
    //then is executed each time the declared signal change
    //Here : write the value of the user choice for displaying purchase prices on the 
    //locaStorage at startup and then each time the value is changing
    effect(() => writeStoredBoolean(SHOW_PURCHASE_PRICES_KEY, this._showPurchasePrices()));
  }

  public toggleShowPurchasePrices() {
    this._showPurchasePrices.update((show) => !show);
  }
}
