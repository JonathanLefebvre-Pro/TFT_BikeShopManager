import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBikeModelsListPage } from './stock-bike-models-list-page';

describe('StockBikeModelsListPage', () => {
  let component: StockBikeModelsListPage;
  let fixture: ComponentFixture<StockBikeModelsListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeModelsListPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeModelsListPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
