import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBikeModelsEditPage } from './stock-bike-models-edit-page';

describe('StockBikeModelsEditPage', () => {
  let component: StockBikeModelsEditPage;
  let fixture: ComponentFixture<StockBikeModelsEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeModelsEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeModelsEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
