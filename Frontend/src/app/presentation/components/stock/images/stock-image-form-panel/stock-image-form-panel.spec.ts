import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_IMAGE } from '@/app/testing/test-fixtures';
import { AddStockImageFormData } from '@forms/models/stock/images/addStockImageFormData';
import { StockImageFormPanel } from './stock-image-form-panel';

describe('StockImageFormPanel', () => {
  let component: StockImageFormPanel;
  let fixture: ComponentFixture<StockImageFormPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockImageFormPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockImageFormPanel);
    fixture.componentRef.setInput('owner', { articleId: 1, bikeModelId: null });
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  const input = (id: string) => fixture.nativeElement.querySelector(`input#${id}`) as HTMLInputElement;
  const submit = () => fixture.nativeElement.querySelector('input[type="submit"]') as HTMLInputElement;
  const type = async (id: string, value: string) => {
    input(id).value = value;
    input(id).dispatchEvent(new Event('input'));
    await fixture.whenStable();
  };

  it('should create an empty add form', () => {
    expect(component).toBeTruthy();
    expect(submit().value).toBe('Add');
    expect(submit().disabled).toBe(true);
    expect(fixture.nativeElement.querySelector('.preview').textContent).toContain('enter a valid url');
  });

  it('should refuse an url that is not http(s)', async () => {
    await type('ImageName', 'Front');
    await type('ImageUrl', 'ftp://www.example.com/a.jpg');
    expect(submit().disabled).toBe(true);
  });

  it('should emit the form data with the owner', async () => {
    let emitted: AddStockImageFormData | undefined;
    component.onSaveStockImageEvent.subscribe((data) => (emitted = data));
    await type('ImageName', 'Front');
    await type('ImageUrl', 'https://www.example.com/a.jpg');
    expect(fixture.nativeElement.querySelector('.preview img').getAttribute('src')).toBe('https://www.example.com/a.jpg');

    submit().click();
    await fixture.whenStable();
    expect(emitted).toEqual({ articleId: 1, bikeModelId: null, url: 'https://www.example.com/a.jpg', imageName: 'Front' });
  });

  it('should be filled with the image to edit', async () => {
    fixture.componentRef.setInput('image', TEST_STOCK_IMAGE);
    await fixture.whenStable();
    expect(submit().value).toBe('Save');
    expect(input('ImageName').value).toBe(TEST_STOCK_IMAGE.imageName);
    expect(input('ImageUrl').value).toBe(TEST_STOCK_IMAGE.url);
  });

  it('should show a placeholder when the preview does not load', async () => {
    fixture.componentRef.setInput('image', TEST_STOCK_IMAGE);
    await fixture.whenStable();
    fixture.nativeElement.querySelector('.preview img').dispatchEvent(new Event('error'));
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('.preview').textContent).toContain('Image unavailable');
  });
});
