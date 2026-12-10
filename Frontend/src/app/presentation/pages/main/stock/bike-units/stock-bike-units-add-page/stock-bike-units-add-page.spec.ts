import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBikeUnitsAddPage } from './stock-bike-units-add-page';

describe('StockBikeUnitsAddPage', () => {
  let component: StockBikeUnitsAddPage;
  let fixture: ComponentFixture<StockBikeUnitsAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeUnitsAddPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeUnitsAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
