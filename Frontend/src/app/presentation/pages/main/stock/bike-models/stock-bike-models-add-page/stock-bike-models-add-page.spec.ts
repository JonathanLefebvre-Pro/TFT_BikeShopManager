import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBikeModelsAddPage } from './stock-bike-models-add-page';

describe('StockBikeModelsAddPage', () => {
  let component: StockBikeModelsAddPage;
  let fixture: ComponentFixture<StockBikeModelsAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeModelsAddPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeModelsAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
