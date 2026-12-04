# To do :

### Stock

[x] Implement stock controllers (Completed)

[x] Add stock dtos (Completed)

[x] Implement stock dto mappers

[x] Check stock dtos required fields

[x] Implement stock dto validators

[x] Implement udpate stock repositories

[x] Validation for EAN

[x] Validation for url

[x] Validation for Customer HiredAt and ContractEndAt dates

[x] Async validation for id's on dto's (Contact db to check if Id exist) 

[ ] Validation for Categories : CHECK (ParentCategoryId IS NULL OR ParentCategoryId <> Id))

[ ] Problem with Add category that already exist (Ex : vtt with bike or article categories already exist => unique key violation)
{
  "name": "vtt",
  "description": null,
  "parentCategoryId": null,
  "domain": "bike"
}

[ ] Problem with getting category by name if we have two categories with the same name

[ ] Problem with updating category that already exist with the same name, parent id and domain name properties

[ ] Test Image, BikeModel, BikeUnit and Article with Scalar