import { ComponentFixture, TestBed } from '@angular/core/testing';
import { StockVatRateAddPanel } from './stock-vat-rate-add-panel';

describe('StockVatRateAddPanel', () => {
  let component: StockVatRateAddPanel;
  let fixture: ComponentFixture<StockVatRateAddPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockVatRateAddPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockVatRateAddPanel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
