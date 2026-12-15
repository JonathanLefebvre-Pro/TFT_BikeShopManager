import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockLocationsAddPage } from './stock-locations-add-page';

describe('StockLocationsAddPage', () => {
  let component: StockLocationsAddPage;
  let fixture: ComponentFixture<StockLocationsAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockLocationsAddPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockLocationsAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
