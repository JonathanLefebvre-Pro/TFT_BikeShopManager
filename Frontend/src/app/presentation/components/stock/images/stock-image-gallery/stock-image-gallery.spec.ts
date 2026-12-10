import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { TEST_STOCK_IMAGE } from '@/app/testing/test-fixtures';
import { StockImageGallery } from './stock-image-gallery';

async function setup(role: UserRoles) {
  await TestBed.configureTestingModule({
    imports: [StockImageGallery],
    providers: [provideTestAuthRole(role), provideHttpClient(), provideHttpClientTesting()],
  }).compileComponents();

  const fixture: ComponentFixture<StockImageGallery> = TestBed.createComponent(StockImageGallery);
  fixture.componentRef.setInput('images', [TEST_STOCK_IMAGE]);
  fixture.componentRef.setInput('owner', { articleId: 1, bikeModelId: null });
  await fixture.whenStable();
  return fixture;
}

describe('StockImageGallery', () => {
  const query = <T extends Element>(fixture: ComponentFixture<StockImageGallery>, selector: string) =>
    fixture.nativeElement.querySelector(selector) as T;

  it('should display the thumbnails', async () => {
    const fixture = await setup(UserRoles.Admin);
    expect(query<HTMLImageElement>(fixture, 'img').getAttribute('src')).toBe(TEST_STOCK_IMAGE.url);
    expect(query<HTMLElement>(fixture, '.name').textContent).toContain(TEST_STOCK_IMAGE.imageName);
  });

  it('should display a message without images', async () => {
    const fixture = await setup(UserRoles.Admin);
    fixture.componentRef.setInput('images', []);
    await fixture.whenStable();
    expect(query<HTMLElement>(fixture, '.empty').textContent).toContain('No image');
  });

  it('should show a placeholder for a broken link', async () => {
    const fixture = await setup(UserRoles.Admin);
    query<HTMLImageElement>(fixture, 'img').dispatchEvent(new Event('error'));
    await fixture.whenStable();
    expect(query<HTMLElement>(fixture, '.broken').textContent).toContain('Image unavailable');
  });

  it('should disable add, edit and delete for a Mechanic', async () => {
    const fixture = await setup(UserRoles.Mechanic);
    expect(query<HTMLButtonElement>(fixture, 'button.add').disabled).toBe(true);
    expect(query<HTMLButtonElement>(fixture, 'button.edit').disabled).toBe(true);
    expect(query<HTMLButtonElement>(fixture, 'button.delete').disabled).toBe(true);
  });

  it('should allow add and edit but not delete for a Seller', async () => {
    const fixture = await setup(UserRoles.Seller);
    expect(query<HTMLButtonElement>(fixture, 'button.add').disabled).toBe(false);
    expect(query<HTMLButtonElement>(fixture, 'button.edit').disabled).toBe(false);
    expect(query<HTMLButtonElement>(fixture, 'button.delete').disabled).toBe(true);
  });

  it('should open the edit form filled with the image', async () => {
    const fixture = await setup(UserRoles.Admin);
    query<HTMLButtonElement>(fixture, 'button.edit').click();
    await fixture.whenStable();
    expect(query<HTMLInputElement>(fixture, 'input#ImageName').value).toBe(TEST_STOCK_IMAGE.imageName);
    expect(query<HTMLElement>(fixture, 'button.add')).toBeNull();
  });

  it('should delete the image after confirmation, then notify the page', async () => {
    const fixture = await setup(UserRoles.Admin);
    const http = TestBed.inject(HttpTestingController);
    let changed = false;
    fixture.componentInstance.onStockImagesChangedEvent.subscribe(() => (changed = true));

    query<HTMLButtonElement>(fixture, 'button.delete').click();
    await fixture.whenStable();
    query<HTMLButtonElement>(fixture, 'app-confirm-dialog button.confirm').click();

    const request = http.expectOne(`/api/Stock/Image/DeleteAsync/${TEST_STOCK_IMAGE.id}`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null, { status: 204, statusText: 'No Content' });
    expect(changed).toBe(true);
    http.verify();
  });

  it('should display an error when the delete fails', async () => {
    const fixture = await setup(UserRoles.Admin);
    const http = TestBed.inject(HttpTestingController);
    query<HTMLButtonElement>(fixture, 'button.delete').click();
    query<HTMLButtonElement>(fixture, 'app-confirm-dialog button.confirm').click();
    http.expectOne(`/api/Stock/Image/DeleteAsync/${TEST_STOCK_IMAGE.id}`).flush(null, { status: 403, statusText: 'Forbidden' });
    await fixture.whenStable();
    expect(query<HTMLElement>(fixture, '.error-message').textContent).toContain('You are not allowed to do this action !');
  });
});
