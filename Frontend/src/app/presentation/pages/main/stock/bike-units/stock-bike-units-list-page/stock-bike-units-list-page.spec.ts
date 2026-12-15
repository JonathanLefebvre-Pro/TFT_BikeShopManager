import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBikeUnitsListPage } from './stock-bike-units-list-page';

describe('StockBikeUnitsListPage', () => {
  let component: StockBikeUnitsListPage;
  let fixture: ComponentFixture<StockBikeUnitsListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeUnitsListPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeUnitsListPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
