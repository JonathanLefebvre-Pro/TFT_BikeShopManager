import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBikeUnitsEditPage } from './stock-bike-units-edit-page';

describe('StockBikeUnitsEditPage', () => {
  let component: StockBikeUnitsEditPage;
  let fixture: ComponentFixture<StockBikeUnitsEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeUnitsEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeUnitsEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
