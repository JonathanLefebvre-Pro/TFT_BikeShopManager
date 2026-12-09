import { ComponentFixture, TestBed } from '@angular/core/testing';
import { StockBrandAddPanel } from './stock-brand-add-panel';

describe('StockBrandAddPanel', () => {
  let component: StockBrandAddPanel;
  let fixture: ComponentFixture<StockBrandAddPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBrandAddPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBrandAddPanel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
