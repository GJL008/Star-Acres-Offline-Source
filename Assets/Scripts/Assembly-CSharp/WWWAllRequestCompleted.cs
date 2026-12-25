using System.Collections.Generic;
using UnityEngine;

public delegate void WWWAllRequestCompleted(List<WWW> results, ErrorCode error_code, LoadCommand command);
public delegate void WWWAllRequestCompleted<T>(List<T> results);
