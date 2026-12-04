namespace Finance.Core;

public interface IStatementParser
{
    ImportResult Parse(TextReader reader);
}