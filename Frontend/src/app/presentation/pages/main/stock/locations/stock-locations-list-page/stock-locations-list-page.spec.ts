import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockLocationsListPage } from './stock-locations-list-page';

describe('StockLocationsListPage', () => {
  let component: StockLocationsListPage;
  let fixture: ComponentFixture<StockLocationsListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockLocationsListPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockLocationsListPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
