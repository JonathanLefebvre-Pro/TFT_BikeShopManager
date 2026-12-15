import { AddStockImageFormData } from "@/app/presentation/forms/models/stock/images/addStockImageFormData";
import { apply, schema, validate } from "@angular/forms/signals";
import {
  stockOptionalIdValidationSchema,
  stockRequiredTextValidationSchema
} from "./stockSharedValidationSchema";

// Same rules for StockImageAddDtoValidator and StockImageUpdateDtoValidator.

const urlMinChar: number = 10;
const urlMaxChar: number = 255;
export const stockImageUrlValidationSchema = schema<string>((url) => {
  apply(url, stockRequiredTextValidationSchema("Url", urlMinChar, urlMaxChar)),
  // Absolute url with an http or https scheme (ex : https://www.example.com/image.jpg)
  validate(url, ({ value }) => {
    const url = value();
    if (!url) return undefined;
    if (!URL.canParse(url)) return { kind: 'url', message: "Url must be a valid http(s) url !" };
    const protocol = new URL(url).protocol;
    if (protocol !== 'http:' && protocol !== 'https:') return { kind: 'url', message: "Url must be a valid http(s) url !" };
    return undefined;
  })
});

const imageNameMinChar: number = 2;
const imageNameMaxChar: number = 100;
export const stockImageNameValidationSchema = stockRequiredTextValidationSchema("Image name", imageNameMinChar, imageNameMaxChar);

export const stockImageValidationSchema = schema<AddStockImageFormData>((image) => {
  apply(image.articleId, stockOptionalIdValidationSchema("Article")),
  apply(image.bikeModelId, stockOptionalIdValidationSchema("Bike model")),
  apply(image.url, stockImageUrlValidationSchema),
  apply(image.imageName, stockImageNameValidationSchema),

  // SQL : CK_Images_SingleOwner => an image belongs to exactly one owner (Article OR BikeModel)
  validate(image.articleId, ({ value, valueOf }) => {
    const hasArticle = value() !== null;
    const hasBikeModel = valueOf(image.bikeModelId) !== null;
    if (hasArticle === hasBikeModel) return { kind: 'singleOwner', message: "Exactly one of article or bike model must be set !" };
    return undefined;
  })
});
