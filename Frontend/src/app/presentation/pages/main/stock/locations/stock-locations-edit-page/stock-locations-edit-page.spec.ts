import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockLocationsEditPage } from './stock-locations-edit-page';

describe('StockLocationsEditPage', () => {
  let component: StockLocationsEditPage;
  let fixture: ComponentFixture<StockLocationsEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockLocationsEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockLocationsEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
