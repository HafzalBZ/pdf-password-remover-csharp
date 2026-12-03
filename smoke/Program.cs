using HafzalBZ;
await Console.OpenStandardOutput().WriteAsync(await PdfPasswordRemover.DecryptPdfAsync(args[0], args[1]));
