import { ComponentFixture, TestBed } from '@angular/core/testing';
import { StockLocationAddPanel } from './stock-location-add-panel';

describe('StockLocationAddPanel', () => {
  let component: StockLocationAddPanel;
  let fixture: ComponentFixture<StockLocationAddPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockLocationAddPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockLocationAddPanel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
