using HafzalBZ;
try
{
    await Console.OpenStandardOutput().WriteAsync(await PdfPasswordRemover.DecryptPdfAsync(args[0], args[1]));
    return 0;
}
catch (IOException error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
