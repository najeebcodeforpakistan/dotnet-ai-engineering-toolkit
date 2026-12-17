# .NET AI Engineering Toolkit

## A real quote on the wrong page

A support answer says “five working days” and points to page 7. Both the manual and the terms have a page 7. Only the manual mentions refunds. A citation needs a document identity as well as a page number.

The console shows the retrieved pages. Try `shipping` and then `warranty`. The second query produces no matching evidence. In a model-backed application, pass only authorized pages into the index and keep the exact set returned for this turn. Check any proposed quote against those hits.

```csharp
var hits = index.Search("refunds");
var valid = EvidenceIndex.ContainsQuote(hits,
    new Citation("manual", 7, "five working days"));
```

The ranking score is the fraction of distinct query terms found on a page after simple tokenization and stop word removal. It is unrelated to answer confidence. Equal scores sort by document then page. The tests deliberately swap document IDs and try a real quote from an unretrieved page.

## Where a model can still go wrong

An exact quote can be taken out of context. This checker only verifies provenance. It cannot judge entailment, authorize access, parse PDFs or detect misleading omissions. Add a domain-specific evaluation set before replacing lexical matching with embeddings.

[Related PDF project on DevHub](https://devhub.loadlinkerhub.com/blog/build-dotnet-rag-api-pdf-page-citations-csharp)
